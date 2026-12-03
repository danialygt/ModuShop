using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.Modules.Accounting.Infrastructure;

public sealed class ReturnApprovedAccountingHandler : IntegrationEventHandlerBase<ReturnApprovedIntegrationEvent>
{
    private readonly IAccountingModuleApi _accounting;

    public ReturnApprovedAccountingHandler(IAccountingModuleApi accounting) => _accounting = accounting;

    public override string EventType => "returning.approved";

    protected override Task HandleAsync(ReturnApprovedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
        => _accounting.PostRefundAsync(
            integrationEvent.ReturnId,
            integrationEvent.OrderId,
            integrationEvent.RefundAmount,
            integrationEvent.Currency,
            idempotencyKey: $"refund:{integrationEvent.ReturnId:N}",
            cancellationToken);
}