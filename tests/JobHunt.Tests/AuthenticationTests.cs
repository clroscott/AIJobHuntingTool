using System.Net;
using System.Net.Http.Json;
using JobHunt.Api.Authentication;
using JobHunt.Infrastructure.Data;
using JobHunt.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JobHunt.Tests;

public sealed class AuthenticationTests
{
    private const string Email = "synthetic-owner@example.test";
    private const string Password = "Synthetic passphrase for tests only";

    [Fact]
    public async Task BootstrapIsOneTimeAndPersistsOnlyAFrameworkHash()
    {
        await using var factory = new AuthenticationFactory();
        using var scope = factory.Services.CreateScope();
        var bootstrap = scope.ServiceProvider.GetRequiredService<OwnerBootstrapService>();
        Assert.True((await bootstrap.CreateAsync(Email, Password, default)).Succeeded);
        Assert.False((await bootstrap.CreateAsync("second@example.test", Password, default)).Succeeded);
        var database = scope.ServiceProvider.GetRequiredService<JobHuntDbContext>();
        var user = await database.Users.SingleAsync();
        Assert.NotEqual(Password, user.PasswordHash);
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.True(await users.CheckPasswordAsync(user, Password));
        Assert.True((await users.DeleteAsync(user)).Succeeded);
        // Removing the account must never reopen first-run setup.
        Assert.False((await bootstrap.CreateAsync(Email, Password, default)).Succeeded);
        Assert.Single(await database.OwnerBootstrapStates.ToListAsync());
    }

    [Fact]
    public async Task InvalidBootstrapDoesNotConsumeFirstRunSetup()
    {
        await using var factory = new AuthenticationFactory();
        using var scope = factory.Services.CreateScope();
        var bootstrap = scope.ServiceProvider.GetRequiredService<OwnerBootstrapService>();
        Assert.False((await bootstrap.CreateAsync(Email, "short", default)).Succeeded);
        Assert.True((await bootstrap.CreateAsync(Email, Password, default)).Succeeded);
    }

    [Fact]
    public async Task LoginMeAndLogoutRevokeTheSameCookieOnReplay()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        using var client = factory.HttpsClient();
        using var login = await LoginAsync(client, Email, Password);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var cookieHeader = login.Headers.GetValues("Set-Cookie")
            .Last(value => value.StartsWith("__Host-JobHunt.Auth=", StringComparison.Ordinal));
        Assert.Contains("secure", cookieHeader, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookieHeader, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookieHeader, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("expires=", cookieHeader, StringComparison.OrdinalIgnoreCase);
        var user = await client.GetFromJsonAsync<CurrentUser>("/api/auth/me");
        Assert.Equal(Email, user!.Email);

        using var logout = await SendWithTokenAsync(client, "logout");
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        using var replay = factory.HttpsClient(handleCookies: false);
        replay.DefaultRequestHeaders.Add("Cookie", cookieHeader.Split(';')[0]);
        using var rejected = await replay.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, rejected.StatusCode);
    }

    [Fact]
    public async Task LogoutInvalidatesOtherBrowserSessions()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        using var first = factory.HttpsClient();
        using var second = factory.HttpsClient();
        using var firstLogin = await LoginAsync(first, Email, Password);
        using var secondLogin = await LoginAsync(second, Email, Password);
        Assert.Equal(HttpStatusCode.OK, firstLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondLogin.StatusCode);
        using var logout = await SendWithTokenAsync(first, "logout");
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        using var secondSession = await second.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, secondSession.StatusCode);
    }

    [Fact]
    public async Task ActiveUseCannotExtendTheEightHourSessionLifetime()
    {
        var clock = new AdvancingTimeProvider();
        await using var factory = new AuthenticationFactory(clock);
        await factory.SeedOwnerAsync();
        using var client = factory.HttpsClient();
        using var login = await LoginAsync(client, Email, Password);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        clock.Advance(TimeSpan.FromHours(7.5));
        using var activeSession = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, activeSession.StatusCode);

        clock.Advance(TimeSpan.FromHours(1));
        using var expiredSession = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, expiredSession.StatusCode);
    }

    [Fact]
    public async Task MeUsesTheSignedInAccountAndIgnoresSuppliedUserIds()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        var second = new ApplicationUser
        {
            Id = Guid.NewGuid(), UserName = "synthetic-second@example.test", Email = "synthetic-second@example.test"
        };
        using (var scope = factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            Assert.True((await users.CreateAsync(second, Password)).Succeeded);
        }
        using var client = factory.HttpsClient();
        using var login = await LoginAsync(client, Email, Password);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var me = await client.GetFromJsonAsync<CurrentUser>($"/api/auth/me?userId={second.Id}");
        Assert.Equal(Email, me!.Email);
        Assert.NotEqual(second.Id, me.Id);
    }

    [Fact]
    public async Task ATokenFromAnotherBrowserCannotAuthorizeLogin()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        using var first = factory.HttpsClient();
        using var second = factory.HttpsClient();
        var foreignToken = await first.GetFromJsonAsync<TokenResponse>("/api/auth/antiforgery");
        _ = await second.GetFromJsonAsync<TokenResponse>("/api/auth/antiforgery");
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new LoginRequest(Email, Password))
        };
        request.Headers.Add("X-XSRF-TOKEN", foreignToken!.Token);
        using var response = await second.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LockoutAndUnknownAccountsReturnTheSameGenericFailure()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        using var client = factory.HttpsClient();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var failed = await LoginAsync(client, Email, "Incorrect synthetic passphrase");
            Assert.Equal(HttpStatusCode.Unauthorized, failed.StatusCode);
        }
        using var locked = await LoginAsync(client, Email, Password);
        using var unknown = await LoginAsync(client, "unknown@example.test", Password);
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal((await locked.Content.ReadFromJsonAsync<ProblemResponse>())!.Detail,
            (await unknown.Content.ReadFromJsonAsync<ProblemResponse>())!.Detail);
    }

    [Fact]
    public async Task MfaAccountCannotReceiveAPasswordOnlySession()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        using (var scope = factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = (await users.FindByEmailAsync(Email))!;
            Assert.True((await users.SetTwoFactorEnabledAsync(user, true)).Succeeded);
        }
        using var client = factory.HttpsClient();
        using var login = await LoginAsync(client, Email, Password);
        Assert.Equal(HttpStatusCode.Conflict, login.StatusCode);
        using var me = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task MutationsNeedCsrfAndCredentialsAreRejectedOverHttp()
    {
        await using var factory = new AuthenticationFactory();
        await factory.SeedOwnerAsync();
        using var client = factory.HttpsClient();
        using var missingToken = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(Email, Password));
        Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);
        using var login = await LoginAsync(client, Email, Password);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        using var logoutWithoutToken = await client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.BadRequest, logoutWithoutToken.StatusCode);
        using var me = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);

        using var http = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("http://localhost") });
        using var insecure = await http.GetAsync("/api/auth/antiforgery");
        Assert.Equal(HttpStatusCode.BadRequest, insecure.StatusCode);
        Assert.Contains("HTTPS", await insecure.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ExcessiveLoginAttemptsAreRateLimited()
    {
        await using var factory = new AuthenticationFactory();
        using var client = factory.HttpsClient();
        for (var attempt = 0; attempt < 10; attempt++)
        {
            using var failure = await LoginAsync(client, "unknown@example.test", Password);
            Assert.Equal(HttpStatusCode.Unauthorized, failure.StatusCode);
        }
        using var limited = await LoginAsync(client, "unknown@example.test", Password);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.NotNull(limited.Headers.RetryAfter);
    }

    [Fact]
    public async Task NoDatabaseHasAUsefulSetupResponseAndNoRegistrationEndpoint()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        using var token = await client.GetAsync("/api/auth/antiforgery");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, token.StatusCode);
        using var registration = await client.PostAsJsonAsync("/api/auth/register", new { Email, Password });
        Assert.False(registration.IsSuccessStatusCode);
    }

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password) =>
        SendWithTokenAsync(client, "login", JsonContent.Create(new LoginRequest(email, password)));

    private static async Task<HttpResponseMessage> SendWithTokenAsync(HttpClient client, string action, HttpContent? content = null)
    {
        var token = await client.GetFromJsonAsync<TokenResponse>("/api/auth/antiforgery");
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/auth/{action}") { Content = content };
        request.Headers.Add("X-XSRF-TOKEN", token!.Token);
        return await client.SendAsync(request);
    }

    private sealed record TokenResponse(string Token);
    private sealed record ProblemResponse(string Detail);

    private sealed class AdvancingTimeProvider : TimeProvider
    {
        private DateTimeOffset now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => now;
        public void Advance(TimeSpan interval) => now += interval;
    }

    private sealed class AuthenticationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection connection = new("Data Source=:memory:");
        private readonly TimeProvider? clock;

        public AuthenticationFactory(TimeProvider? clock = null)
        {
            this.clock = clock;
            connection.Open();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.Replace(ServiceDescriptor.Singleton(new AuthenticationAvailability(true)));
                services.AddJobHuntIdentity(options => options.UseSqlite(connection));
                if (clock is not null)
                {
                    services.Configure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme,
                        options => options.TimeProvider = clock);
                    services.Configure<SecurityStampValidatorOptions>(options => options.TimeProvider = clock);
                }
            });
        }

        protected override Microsoft.Extensions.Hosting.IHost CreateHost(Microsoft.Extensions.Hosting.IHostBuilder builder)
        {
            var host = base.CreateHost(builder);
            using var scope = host.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<JobHuntDbContext>().Database.EnsureCreated();
            return host;
        }

        public HttpClient HttpsClient(bool handleCookies = true) => CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"), HandleCookies = handleCookies, AllowAutoRedirect = false
        });

        public async Task SeedOwnerAsync()
        {
            using var scope = Services.CreateScope();
            var result = await scope.ServiceProvider.GetRequiredService<OwnerBootstrapService>().CreateAsync(Email, Password, default);
            Assert.True(result.Succeeded);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) connection.Dispose();
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
