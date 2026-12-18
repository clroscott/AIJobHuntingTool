using JobHunt.Api.Security;
using JobHunt.Application;
using JobHunt.Infrastructure;
using JobHunt.Infrastructure.Data;
using JobHunt.Infrastructure.Identity;
using JobHunt.Api.Authentication;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
FoundationRuntime.Validate(builder.Environment.EnvironmentName,
    builder.Configuration.GetValue<bool>("Foundation:PersonalDataEnabled"));
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddDataProtection()
    .SetApplicationName("JobHunt.Synthetic.v1")
    .UseEphemeralDataProtectionProvider();

// Account creation is local CLI only; public registration remains unavailable.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__Host-JobHunt.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = false;
    // Keep Identity's principal validation when customizing API redirect behavior.
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
    options.Cookie.Name = "__Host-JobHunt.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services.AddControllers(options => options.Filters.Add<ValidateAntiforgeryHeaderFilter>());
builder.Services.AddScoped<RequireIdentityDatabaseFilter>();
builder.Services.AddSingleton<UnknownUserPasswordVerifier>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = "60";
        return ValueTask.CompletedTask;
    };
    options.AddPolicy("authentication", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0
        }));
});

var connection = builder.Configuration.GetConnectionString("JobHunt");
var databaseConfigured = !string.IsNullOrWhiteSpace(connection);
builder.Services.AddSingleton(new AuthenticationAvailability(databaseConfigured));
if (databaseConfigured)
{
    DatabaseEnvironmentGuard.Validate(builder.Environment.EnvironmentName,
        connection!, builder.Configuration["DatabaseSafety:ExpectedDatabase"]);
    builder.Services.AddJobHuntIdentity(options => options.UseSqlServer(connection));
}

var app = builder.Build();
if (builder.Configuration.GetValue<bool>("bootstrap-owner"))
{
    await OwnerSetupCommand.RunAsync(app, databaseConfigured);
    return;
}
app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/auth") && !context.Request.IsHttps)
    {
        await Results.Problem(statusCode: 400, title: "Authentication requires HTTPS").ExecuteAsync(context);
        return;
    }
    await next(context);
});
app.UseRouting();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapGet("/health/live", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
app.MapGet("/api/system", () => new FoundationStatus(
    "synthetic-development", databaseConfigured, false, false, false)).AllowAnonymous();
app.MapGet("/api/session", () => Results.Ok(new { authenticated = true })).RequireAuthorization();
if (app.Environment.IsDevelopment()) app.MapOpenApi().AllowAnonymous();
app.MapControllers();
app.Run();

public partial class Program;
