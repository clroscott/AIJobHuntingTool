using JobHunt.Api.Security;
using JobHunt.Application;
using JobHunt.Infrastructure;
using JobHunt.Infrastructure.Data;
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

// No account bootstrap, registration, or sign-in endpoint is exposed in this slice.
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

var connection = builder.Configuration.GetConnectionString("JobHunt");
var databaseConfigured = !string.IsNullOrWhiteSpace(connection);
if (databaseConfigured)
{
    DatabaseEnvironmentGuard.Validate(builder.Environment.EnvironmentName,
        connection!, builder.Configuration["DatabaseSafety:ExpectedDatabase"]);
    builder.Services.AddDbContext<JobHuntDbContext>(options => options.UseSqlServer(connection));
    builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequiredLength = 15;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.User.RequireUniqueEmail = true;
    }).AddEntityFrameworkStores<JobHuntDbContext>().AddSignInManager();
}

var app = builder.Build();
app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health/live", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
app.MapGet("/api/system", () => new FoundationStatus(
    "synthetic-development", databaseConfigured, false, false, false)).AllowAnonymous();
app.MapGet("/api/session", () => Results.Ok(new { authenticated = true })).RequireAuthorization();
if (app.Environment.IsDevelopment()) app.MapOpenApi().AllowAnonymous();
app.MapControllers();
app.Run();

public partial class Program;
