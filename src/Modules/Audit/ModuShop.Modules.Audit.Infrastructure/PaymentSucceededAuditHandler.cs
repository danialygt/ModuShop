using System.Text.Json;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.Modules.Audit.Infrastructure;

public sealed class PaymentSucceededAuditHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
{
    private readonly IAuditModuleApi _audit;

    public PaymentSucceededAuditHandler(IAuditModuleApi audit) => _audit = audit;

    public override string EventType => "payment.succeeded";

    protected override async Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(new
        {
            integrationEvent.PaymentId,
            integrationEvent.OrderId,
            integrationEvent.Amount,
            integrationEvent.Currency,
            integrationEvent.GatewayReference
        });

        await _audit.RecordAsync(
            eventType: "payment.succeeded",
            aggregateType: "Payment",
            aggregateId: integrationEvent.PaymentId,
            payloadJson: payload,
            actorUserId: null,
            cancellationToken);
    }
}
