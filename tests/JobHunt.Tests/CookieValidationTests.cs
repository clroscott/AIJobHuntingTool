using System.Net;
using System.Security.Claims;
using JobHunt.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace JobHunt.Tests;

public sealed class CookieValidationTests
{
    [Fact]
    public void SqlIdentityConfigurationRegistersTheFrameworkValidator()
    {
        using var factory = new SqlConfiguredFactory();
        using var scope = factory.Services.CreateScope();

        Assert.IsType<SecurityStampValidator<ApplicationUser>>(
            scope.ServiceProvider.GetRequiredService<ISecurityStampValidator>());
    }

    private sealed class SqlConfiguredFactory : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Host configuration is available before minimal-host startup chooses its services.
            builder.UseEnvironment("Testing");
            builder.ConfigureHostConfiguration(configuration => configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:JobHunt"] = "Server=127.0.0.1,1;Database=JobHunt_Testing_Identity;Encrypt=True;TrustServerCertificate=False;Connect Timeout=1",
                    ["DatabaseSafety:ExpectedDatabase"] = "JobHunt_Testing_Identity"
                }));
            return base.CreateHost(builder);
        }
    }

    [Fact]
    public async Task IdentityValidationCanRejectAPreviouslyAcceptedCookie()
    {
        var validator = new RevocableSessionValidator();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services => services.AddSingleton<ISecurityStampValidator>(validator));
        });
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = false,
            AllowAutoRedirect = false
        });
        var options = factory.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())],
            IdentityConstants.ApplicationScheme));
        var ticket = new AuthenticationTicket(principal, new AuthenticationProperties
        {
            IssuedUtc = DateTimeOffset.UtcNow,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(5)
        }, IdentityConstants.ApplicationScheme);
        var cookie = $"{options.Cookie.Name}={options.TicketDataFormat.Protect(ticket)}";
        client.DefaultRequestHeaders.Add("Cookie", cookie);

        using var accepted = await client.GetAsync("/api/session");
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.Equal(1, validator.ValidationCount);

        validator.Revoked = true;

        // Replay the exact same unexpired cookie after server-side revocation.
        using var rejected = await client.GetAsync("/api/session");
        Assert.Equal(HttpStatusCode.Unauthorized, rejected.StatusCode);
        Assert.Null(rejected.Headers.Location);
        Assert.Equal(2, validator.ValidationCount);
    }

    private sealed class RevocableSessionValidator : ISecurityStampValidator
    {
        public bool Revoked { get; set; }
        public int ValidationCount { get; private set; }

        public Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            ValidationCount++;
            if (Revoked) context.RejectPrincipal();
            return Task.CompletedTask;
        }
    }
}
