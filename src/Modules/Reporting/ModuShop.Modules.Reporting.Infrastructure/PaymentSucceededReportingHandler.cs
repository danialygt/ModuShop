using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.Modules.Reporting.Infrastructure;

public sealed class PaymentSucceededReportingHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
{
    private readonly IReportingModuleApi _reporting;

    public PaymentSucceededReportingHandler(IReportingModuleApi reporting) => _reporting = reporting;

    public override string EventType => "payment.succeeded";

    protected override Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
        => _reporting.ApplyPaymentSucceededAsync(
            integrationEvent.PaymentId,
            integrationEvent.OrderId,
            integrationEvent.Amount,
            integrationEvent.Currency,
            DateTime.UtcNow,
            cancellationToken);
}
