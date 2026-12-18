using Microsoft.Data.SqlClient;

namespace JobHunt.Infrastructure.Data;

// Adapted from BudgetApp's environment-specific database guard.
public static class DatabaseEnvironmentGuard
{
    public static void Validate(string connectionString, string? expectedDatabase)
    {
        var connection = new SqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(expectedDatabase) ||
            !expectedDatabase.StartsWith("JobHunt_", StringComparison.OrdinalIgnoreCase) ||
            !connection.InitialCatalog.Equals(expectedDatabase, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Configure an explicit JobHunt_ database and matching DatabaseSafety:ExpectedDatabase. " +
                "Existing application databases must not be reused.");
        }

        if (connection.Encrypt == SqlConnectionEncryptOption.Optional || connection.TrustServerCertificate)
        {
            throw new InvalidOperationException(
                "SQL transport must use encryption with certificate validation.");
        }
    }
}
