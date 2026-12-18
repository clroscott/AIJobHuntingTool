using Microsoft.Data.SqlClient;

namespace JobHunt.Infrastructure.Data;

// Adapted from BudgetApp's environment-specific database guard.
public static class DatabaseEnvironmentGuard
{
    public static void Validate(string environmentName, string connectionString, string? expectedDatabase)
    {
        var databasePrefix = environmentName switch
        {
            "Development" => "JobHunt_Development",
            "Testing" => "JobHunt_Testing",
            _ => throw new InvalidOperationException("Database access is limited to Development and Testing.")
        };
        var connection = new SqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(expectedDatabase) ||
            !(expectedDatabase.Equals(databasePrefix, StringComparison.OrdinalIgnoreCase) ||
              expectedDatabase.StartsWith(databasePrefix + "_", StringComparison.OrdinalIgnoreCase)) ||
            !connection.InitialCatalog.Equals(expectedDatabase, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Configure a {databasePrefix} database (optionally suffixed with _name) and matching " +
                "DatabaseSafety:ExpectedDatabase. Cross-environment databases must not be reused.");
        }

        if (connection.Encrypt == SqlConnectionEncryptOption.Optional || connection.TrustServerCertificate)
        {
            throw new InvalidOperationException(
                "SQL transport must use encryption with certificate validation.");
        }
    }
}
