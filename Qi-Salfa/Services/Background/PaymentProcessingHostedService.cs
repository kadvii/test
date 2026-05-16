using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services.Background;

public class PaymentProcessingHostedService(
    IServiceProvider services,
    ILogger<PaymentProcessingHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Payment processing background service started");

        using var timer = new PeriodicTimer(Interval);

        // Run once immediately on startup, then on the 24h interval
        await RunAsync();

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunAsync();
        }
    }

    private async Task RunAsync()
    {
        try
        {
            using var scope = services.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<IPaymentProcessingService>();
            await processor.ProcessDuePaymentsAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Payment processing run failed");
        }
    }
}
