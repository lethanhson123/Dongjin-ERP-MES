using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RDService.Interface;
using RDService.Model;

namespace API.Services;

public sealed class AnnualLeaveSyncBackgroundService : BackgroundService
{
    private const int RunHour = 7;
    private static readonly long[] CompanyIds = { 16, 17 };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AnnualLeaveSyncBackgroundService> _logger;

    public AnnualLeaveSyncBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AnnualLeaveSyncBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Annual leave sync background service started. Daily run time: {RunHour:00}:00.",
            RunHour);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var nextRunTime = now.Date.AddHours(RunHour);
            if (now >= nextRunTime)
            {
                nextRunTime = nextRunTime.AddDays(1);
            }

            var delay = nextRunTime - now;
            _logger.LogInformation(
                "Annual leave sync will run at {NextRunTime}; waiting {Delay}.",
                nextRunTime,
                delay);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var balanceService = scope.ServiceProvider
                    .GetRequiredService<IAnnualLeaveBalanceService>();
                var year = DateTime.Today.Year;

                foreach (var companyId in CompanyIds)
                {
                    if (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }

                    try
                    {
                        var result = await balanceService.SyncBalanceAsync(
                            new AnnualLeaveBalanceSyncFilter
                            {
                                Year = year,
                                CompanyID = companyId
                            },
                            updatedByMembershipId: 0);

                        if (result.StatusCode.HasValue && result.StatusCode.Value >= 400)
                        {
                            _logger.LogError(
                                "Annual leave sync failed for CompanyID {CompanyId}, Year {Year}: {Message}",
                                companyId,
                                year,
                                result.Message);
                            continue;
                        }

                        _logger.LogInformation(
                            "Annual leave sync completed for CompanyID {CompanyId}, Year {Year}. Employees: {EmployeeCount}; monthly accruals: {MonthlyAccrualCount}; seniority accruals: {SeniorityAccrualCount}.",
                            companyId,
                            year,
                            result.BaseModel?.TotalEmployeesSynced ?? 0,
                            result.BaseModel?.MonthlyAccrualsAdded ?? 0,
                            result.BaseModel?.SeniorityAccrualsAdded ?? 0);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(
                            exception,
                            "Annual leave sync threw an exception for CompanyID {CompanyId}, Year {Year}.",
                            companyId,
                            year);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Annual leave sync job failed before processing companies.");
            }
        }

        _logger.LogInformation("Annual leave sync background service stopped.");
    }
}
