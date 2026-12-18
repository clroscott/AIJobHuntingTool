using System.Security.Cryptography;
using JobHunt.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace JobHunt.Api.Authentication;

// Unknown logins still perform a framework password verification, without a real account.
public sealed class UnknownUserPasswordVerifier(IOptions<PasswordHasherOptions> options)
{
    private readonly PasswordHasher<ApplicationUser> hasher = new(options);
    private readonly ApplicationUser user = new();
    private string? hash;
    private readonly object sync = new();

    public void Verify(string password)
    {
        lock (sync)
            hash ??= hasher.HashPassword(user, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        _ = hasher.VerifyHashedPassword(user, hash, password);
    }
}
