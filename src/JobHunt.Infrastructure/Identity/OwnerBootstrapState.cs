namespace JobHunt.Infrastructure.Identity;

public sealed class OwnerBootstrapState
{
    public int Id { get; set; } = 1;
    public DateTimeOffset CompletedAtUtc { get; set; }
}
