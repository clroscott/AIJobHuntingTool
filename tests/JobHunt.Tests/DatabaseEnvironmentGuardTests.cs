using JobHunt.Infrastructure.Data;

namespace JobHunt.Tests;

public sealed class DatabaseEnvironmentGuardTests
{
    [Theory]
    [InlineData("Development", "JobHunt_Production")]
    [InlineData("Development", "JobHunt_Testing")]
    [InlineData("Testing", "JobHunt_Production")]
    [InlineData("Testing", "JobHunt_Development")]
    [InlineData("Development", "JobHunt_DevelopmentOther")]
    [InlineData("Production", "JobHunt_Production")]
    [InlineData("Staging", "JobHunt_Staging")]
    public void MatchingSettingsCannotAuthorizeAnotherEnvironment(string environment, string database)
    {
        var connection = $"Server=localhost;Database={database};Encrypt=True;TrustServerCertificate=False";

        Assert.Throws<InvalidOperationException>(() =>
            DatabaseEnvironmentGuard.Validate(environment, connection, database));
    }

    [Theory]
    [InlineData("Development", "JobHunt_Development")]
    [InlineData("Development", "JobHunt_Development_Synthetic")]
    [InlineData("Testing", "JobHunt_Testing")]
    [InlineData("Testing", "JobHunt_Testing_Ci")]
    [InlineData("Testing", "jobhunt_testing_ci")]
    public void EnvironmentSpecificDatabaseIsAccepted(string environment, string database)
    {
        var connection = $"Server=localhost;Database={database};Encrypt=True;TrustServerCertificate=False";

        DatabaseEnvironmentGuard.Validate(environment, connection, database);
    }

    [Fact]
    public void CorrectEnvironmentStillRequiresEncryptedTransport()
    {
        const string connection = "Server=localhost;Database=JobHunt_Development;Encrypt=False;TrustServerCertificate=False";

        Assert.Throws<InvalidOperationException>(() =>
            DatabaseEnvironmentGuard.Validate("Development", connection, "JobHunt_Development"));
    }
}
