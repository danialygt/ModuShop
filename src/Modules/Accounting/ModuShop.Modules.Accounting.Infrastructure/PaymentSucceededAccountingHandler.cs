using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.Modules.Accounting.Infrastructure;

public sealed class PaymentSucceededAccountingHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
{
    private readonly IAccountingModuleApi _accounting;

    public PaymentSucceededAccountingHandler(IAccountingModuleApi accounting) => _accounting = accounting;

    public override string EventType => "payment.succeeded";

    protected override async Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        await _accounting.PostPaymentReceivedAsync(
            integrationEvent.PaymentId,
            integrationEvent.OrderId,
            integrationEvent.Amount,
            integrationEvent.Currency,
            idempotencyKey: $"payment-received:{integrationEvent.PaymentId:N}",
            cancellationToken);
    }
}
