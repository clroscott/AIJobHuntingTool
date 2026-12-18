using System.ComponentModel.DataAnnotations;
using System.Data;
using JobHunt.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobHunt.Infrastructure.Identity;

// Local CLI only. There is no HTTP registration or bootstrap route.
public sealed class OwnerBootstrapService(JobHuntDbContext database, UserManager<ApplicationUser> users)
{
    public async Task<IdentityResult> CreateAsync(string email, string password, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 ||
            !new EmailAddressAttribute().IsValid(email.Trim()) || password.Length is < 15 or > 128)
            return Failure("Use a valid email and a passphrase of 15–128 characters.");

        await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        if (await database.OwnerBootstrapStates.AnyAsync(cancellationToken) || await database.Users.AnyAsync(cancellationToken))
            return Failure("First-account setup is already complete or accounts already exist. No account was changed.");

        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = email.Trim(), Email = email.Trim() };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded) return result;

        database.OwnerBootstrapStates.Add(new OwnerBootstrapState { CompletedAtUtc = DateTimeOffset.UtcNow });
        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return IdentityResult.Success;
    }

    private static IdentityResult Failure(string description) =>
        IdentityResult.Failed(new IdentityError { Code = "BootstrapUnavailable", Description = description });
}
