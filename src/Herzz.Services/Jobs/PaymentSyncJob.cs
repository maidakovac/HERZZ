using Herzz.Services.Payments;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Herzz.Services.Jobs;

public sealed class PaymentSyncJob(IServiceScopeFactory scopeFactory, ILogger<PaymentSyncJob> logger)
    : PeriodicJob(scopeFactory, logger)
{
    protected override TimeSpan Interval => TimeSpan.FromSeconds(30);

    protected override Task RunAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<PaymentProcessor>().SyncAllAsync(cancellationToken);
}
