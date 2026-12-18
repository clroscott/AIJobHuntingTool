using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JobHunt.Infrastructure.Identity;

namespace JobHunt.Infrastructure.Data;

public sealed class JobHuntDbContext(DbContextOptions<JobHuntDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<OwnerBootstrapState> OwnerBootstrapStates => Set<OwnerBootstrapState>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<OwnerBootstrapState>().ToTable("OwnerBootstrapState",
            table => table.HasCheckConstraint("CK_OwnerBootstrapState_Singleton", "[Id] = 1"));
        builder.Entity<OwnerBootstrapState>().Property(state => state.Id).ValueGeneratedNever();
    }
}
