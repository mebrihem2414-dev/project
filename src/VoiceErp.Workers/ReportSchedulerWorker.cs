using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace VoiceErp.Workers;

/// <summary>
/// Placeholder for the scheduled report runner (docs/10-ROADMAP.md, phase 5).
/// Kept as a real hosted service so the host wiring and shutdown path are exercised today.
/// </summary>
public sealed class ReportSchedulerWorker(ILogger<ReportSchedulerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Report scheduler started.");
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Report scheduler stopped.");
        }
    }
}
