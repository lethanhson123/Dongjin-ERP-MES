using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace API.ZKTeco;


public class ZKTecoDailySyncBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ZKTecoDailySyncBackgroundService> _logger;

    private static readonly TimeSpan _runInterval = TimeSpan.FromHours(1);

    public ZKTecoDailySyncBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ZKTecoDailySyncBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "ZKTeco background service started. ProcessId: {ProcessId}, MachineName: {MachineName}, StartedAt: {StartedAt}.",
            Environment.ProcessId,
            Environment.MachineName,
            DateTime.Now);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var dailyRun = now.Date.AddHours(23).AddMinutes(59);
                if (dailyRun <= now)
                    dailyRun = dailyRun.AddDays(1);

                var hourlyRun = now.Add(_runInterval);
                var nextRun = hourlyRun <= dailyRun ? hourlyRun : dailyRun;
                var scheduleName = hourlyRun <= dailyRun
                    ? "hourly"
                    : "daily 23:59";

                _logger.LogInformation(
                    "ZKTeco sync scheduled ({Schedule}). Next run at {NextRun}.",
                    scheduleName,
                    nextRun);

                await Task.Delay(nextRun - now, stoppingToken);
                await RunSyncAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("ZKTeco background service is stopping at {StoppedAt}.", DateTime.Now);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "ZKTeco background service terminated unexpectedly at {TerminatedAt}.", DateTime.Now);
            throw;
        }
    }

    private async Task RunSyncAsync(CancellationToken stoppingToken)
    {
        var startedAt = DateTime.Now;
        _logger.LogInformation("ZKTeco daily sync started at {StartedAt}.", startedAt);

        try
        {
            var dateBegin = DateTime.Now.Date;
            var dateEnd = DateTime.Now.Date.AddDays(1).AddTicks(-1);

            using var scope = _scopeFactory.CreateScope();
            var syncService = scope.ServiceProvider
                .GetRequiredService<IZKTecoAttendanceSyncService>();

            // Background chạy cho toàn bộ công ty; mỗi máy tự mang CompanyID/CompanyName của mình.
            var summary = await syncService.SyncAsync(
                dateBegin,
                dateEnd,
                auditModel: null,
                cancellationToken: stoppingToken);
            _logger.LogInformation(
                "ZKTeco daily sync completed at {CompletedAt}. Duration: {Duration}. {Summary}",
                DateTime.Now,
                DateTime.Now - startedAt,
                summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "ZKTeco daily sync failed at {FailedAt}. Duration: {Duration}.",
                DateTime.Now,
                DateTime.Now - startedAt);
        }
    }

}
