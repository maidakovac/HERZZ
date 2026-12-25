using Herzz.Services.Appointments;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Herzz.Services.Jobs;

public sealed class ReminderJob(IServiceScopeFactory scopeFactory, ILogger<ReminderJob> logger)
    : PeriodicJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => TimeSpan.FromMinutes(5);

    protected override Task RunAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ReminderService>().SendDueAsync(cancellationToken);
}
