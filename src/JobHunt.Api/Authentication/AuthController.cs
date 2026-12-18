using System.ComponentModel.DataAnnotations;
using JobHunt.Infrastructure.Data;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobHunt.Api.Authentication;

[ApiController, Route("api/auth"), RequestSizeLimit(4096), ServiceFilter(typeof(RequireIdentityDatabaseFilter))]
public sealed class AuthController : ControllerBase
{
    [HttpGet("antiforgery"), AllowAnonymous]
    public IActionResult Antiforgery([FromServices] IAntiforgery antiforgery) =>
        Ok(new { token = antiforgery.GetAndStoreTokens(HttpContext).RequestToken });

    [HttpPost("login"), AllowAnonymous, EnableRateLimiting("authentication")]
    public async Task<IActionResult> Login(LoginRequest request,
        [FromServices] UserManager<ApplicationUser> users,
        [FromServices] SignInManager<ApplicationUser> signIn,
        [FromServices] UnknownUserPasswordVerifier unknownUsers)
    {
        await signIn.SignOutAsync();
        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            unknownUsers.Verify(request.Password);
            return LoginFailed();
        }
        var result = await signIn.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded) return LoginFailed();
        // Never let password-only login bypass an enrolled second factor.
        if (user.TwoFactorEnabled)
            return Problem(statusCode: 409, title: "Additional verification is required",
                detail: "MFA sign-in is not yet available in this development slice.");

        await signIn.SignInAsync(user, isPersistent: false);
        return Ok(new CurrentUser(user.Id, user.Email!));
    }

    [HttpGet("me"), Authorize]
    public async Task<IActionResult> Me([FromServices] UserManager<ApplicationUser> users)
    {
        var user = await users.GetUserAsync(User);
        return user is null ? Unauthorized() : Ok(new CurrentUser(user.Id, user.Email!));
    }

    [HttpPost("logout"), Authorize]
    public async Task<IActionResult> Logout([FromServices] UserManager<ApplicationUser> users,
        [FromServices] SignInManager<ApplicationUser> signIn)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var result = await users.UpdateSecurityStampAsync(user);
        if (!result.Succeeded)
            return Problem(statusCode: 409, title: "Sign-out could not be completed", detail: "Retry sign-out.");
        await signIn.SignOutAsync();
        return NoContent();
    }

    private IActionResult LoginFailed() => Unauthorized(new ProblemDetails
    {
        Status = StatusCodes.Status401Unauthorized,
        Title = "Unable to sign in",
        Detail = "The email address or password is incorrect, or sign-in is unavailable."
    });
}

public sealed record LoginRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);

public sealed record CurrentUser(Guid Id, string Email);
