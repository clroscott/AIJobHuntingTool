using System.Net;
using JobHunt.Infrastructure;
using JobHunt.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace JobHunt.Tests;

public sealed class FoundationTests
{
    [Theory]
    [InlineData("Production", false)]
    [InlineData("Staging", false)]
    [InlineData("Development", true)]
    public void UnreadyRealDataOrDeploymentIsBlocked(string environment, bool enabled) =>
        Assert.Throws<InvalidOperationException>(() => FoundationRuntime.Validate(environment, enabled));

    [Theory]
    [InlineData("BudgetApp_Development", "BudgetApp_Development", false)]
    [InlineData("JobHunt_Production", "JobHunt_Development", false)]
    [InlineData("JobHunt_Development", "JobHunt_Development", true)]
    public void WrongDatabaseOrUntrustedTransportIsBlocked(string database, string expected, bool trust) =>
        Assert.Throws<InvalidOperationException>(() => DatabaseEnvironmentGuard.Validate(
            "Development", $"Server=localhost;Database={database};Encrypt=True;TrustServerCertificate={trust}", expected));

    [Fact]
    public void ExplicitIsolatedDatabaseWithValidatedTransportIsAccepted() =>
        DatabaseEnvironmentGuard.Validate(
            "Development",
            "Server=localhost;Database=JobHunt_Development;Encrypt=True;TrustServerCertificate=False",
            "JobHunt_Development");

    [Fact]
    public async Task HealthWorksWithoutSqlAndPrivateRoutesDenyAnonymousAccess()
    {
        await using var factory = Factory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        using var health = await client.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal("no-store", health.Headers.CacheControl?.ToString());
        Assert.Contains("frame-ancestors 'none'", health.Headers.GetValues("Content-Security-Policy").Single());
        using var session = await client.GetAsync("/api/session");
        Assert.Equal(HttpStatusCode.Unauthorized, session.StatusCode);
        Assert.Null(session.Headers.Location);
    }

    [Fact]
    public async Task ControllerMutationsRejectMissingCsrfTokens()
    {
        await using var factory = Factory().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddControllers().AddApplicationPart(typeof(CsrfProbeController).Assembly)));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        using var response = await client.PostAsync("/api/test/csrf", null);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Invalid antiforgery token", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ControllerMutationAcceptsPairedCsrfCookieAndHeader()
    {
        await using var factory = Factory().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddControllers().AddApplicationPart(typeof(CsrfProbeController).Assembly)));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        var token = await client.GetStringAsync("/api/test/csrf");
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/test/csrf");
        request.Headers.Add("X-XSRF-TOKEN", token);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static WebApplicationFactory<Program> Factory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
}

// Test-only controller, discovered only when explicitly added above.
[ApiController, AllowAnonymous, Route("api/test/csrf")]
public sealed class CsrfProbeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get([FromServices] Microsoft.AspNetCore.Antiforgery.IAntiforgery antiforgery) =>
        Content(antiforgery.GetAndStoreTokens(HttpContext).RequestToken!);

    [HttpPost]
    public IActionResult Post() => Ok();
}
