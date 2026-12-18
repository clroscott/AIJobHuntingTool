namespace JobHunt.Infrastructure;

public static class FoundationRuntime
{
    public static void Validate(string environmentName, bool personalDataEnabled)
    {
        if (environmentName is not ("Development" or "Testing") || personalDataEnabled)
        {
            throw new InvalidOperationException(
                "This foundation supports synthetic Development/Testing only. " +
                "Complete docs/security-readiness.md before enabling real data or deployment.");
        }
    }
}
