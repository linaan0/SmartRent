using Service.Interface;

namespace Web.BackgroundServices;

// Na sekoi nekolku sekundi gi zavrsuva plakjanjata sto cekaat (Pending)
public class PaymentProcessorBackgroundService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PaymentProcessorBackgroundService> _logger;

    public PaymentProcessorBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<PaymentProcessorBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Nov scope sekoj pat, bidejki servisite i DbContext se Scoped
                using var scope = _scopeFactory.CreateScope();
                var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();
                await paymentService.ProcessPendingAsync();
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                // Pri gasenje (stoppingToken e otkazan) greskite se ignoriraat
                // Logiranjeto samo ne smee da go sruši servisot
                try
                {
                    _logger.LogError(ex, "Payment processing loop failed");
                }
                catch
                {
                }
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}