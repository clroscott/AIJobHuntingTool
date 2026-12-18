namespace JobHunt.Application;

public sealed record FoundationStatus(
    string Mode,
    bool DatabaseConfigured,
    bool DiscoveryEnabled,
    bool AiEnabled,
    bool PersonalDataEnabled);
