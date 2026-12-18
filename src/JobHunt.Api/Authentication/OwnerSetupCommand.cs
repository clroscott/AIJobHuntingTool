using System.Text;
using JobHunt.Infrastructure.Identity;

namespace JobHunt.Api.Authentication;

public static class OwnerSetupCommand
{
    public static async Task RunAsync(WebApplication app, bool databaseConfigured)
    {
        if (!databaseConfigured || Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Use an interactive terminal and configure the isolated synthetic database first.");
            Environment.ExitCode = 1;
            return;
        }
        try
        {
            Console.WriteLine("Synthetic first-account setup. This does not enable real-data use or start a web listener.");
            Console.WriteLine($"Environment: {app.Environment.EnvironmentName}; database: {app.Configuration["DatabaseSafety:ExpectedDatabase"]}");
            Console.Write("Account email: ");
            var email = Console.ReadLine() ?? string.Empty;
            Console.Write("Passphrase (15–128 characters, hidden): ");
            var password = ReadPassword();
            Console.Write("Confirm passphrase (hidden): ");
            var confirmation = ReadPassword();
            if (password != confirmation)
            {
                Console.Error.WriteLine("Passphrases do not match. Nothing was saved.");
                Environment.ExitCode = 1;
                return;
            }
            using var scope = app.Services.CreateScope();
            var result = await scope.ServiceProvider.GetRequiredService<OwnerBootstrapService>()
                .CreateAsync(email, password, CancellationToken.None);
            if (!result.Succeeded)
            {
                Console.Error.WriteLine("Setup refused. Use a valid email/passphrase and an installation with no prior accounts or completed setup.");
                Environment.ExitCode = 1;
                return;
            }
            Console.WriteLine("First account created. Further bootstrap attempts are disabled.");
        }
        catch (Exception)
        {
            // Never print credentials, connection strings, or provider exceptions.
            Console.Error.WriteLine("Setup failed. Check database availability and migrations before retrying. No web listener was started.");
            Environment.ExitCode = 1;
        }
    }

    private static string ReadPassword()
    {
        var value = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && value.Length > 0) value.Length--;
            else if (!char.IsControl(key.KeyChar))
            {
                if (value.Length >= 128)
                    throw new InvalidOperationException("Passphrase exceeds 128 characters.");
                value.Append(key.KeyChar);
            }
        }
        Console.WriteLine();
        return value.ToString();
    }
}
