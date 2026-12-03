using Microsoft.Extensions.Logging;
using ModuShop.Modules.Payment.Application.Abstractions;

namespace ModuShop.Modules.Payment.Infrastructure;

public sealed class SimulatedPaymentGateway : IPaymentGateway
{
    private readonly ILogger<SimulatedPaymentGateway> _logger;

    public SimulatedPaymentGateway(ILogger<SimulatedPaymentGateway> logger) => _logger = logger;

    public Task<PaymentGatewayResult> ChargeAsync(
        Guid paymentId,
        Guid orderId,
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Simulated charge for payment {PaymentId} order {OrderId}: {Amount} {Currency}",
            paymentId,
            orderId,
            amount,
            currency);

        var reference = $"sim-{paymentId:N}"[..20];
        return Task.FromResult(new PaymentGatewayResult(true, reference, null));
    }
}
