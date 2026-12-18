using JobHunt.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);
FoundationRuntime.Validate(builder.Environment.EnvironmentName,
    builder.Configuration.GetValue<bool>("Foundation:PersonalDataEnabled"));
builder.Services.AddHostedService<FoundationWorker>();
await builder.Build().RunAsync();

internal sealed class FoundationWorker(ILogger<FoundationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Synthetic worker host started. No sources, AI calls, or schedules are enabled.");
        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }
}
