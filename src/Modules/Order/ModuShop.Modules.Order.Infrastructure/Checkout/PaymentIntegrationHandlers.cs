using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Order.Application.Checkout;

namespace ModuShop.Modules.Order.Infrastructure.Checkout;

public sealed class PaymentSucceededCheckoutHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
{
    private readonly ICheckoutProcessManager _processManager;

    public PaymentSucceededCheckoutHandler(ICheckoutProcessManager processManager)
        => _processManager = processManager;

    public override string EventType => "payment.succeeded";

    protected override Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
        => _processManager.HandlePaymentSucceededAsync(integrationEvent.OrderId, integrationEvent.PaymentId, cancellationToken);
}

public sealed class PaymentFailedCheckoutHandler : IntegrationEventHandlerBase<PaymentFailedIntegrationEvent>
{
    private readonly ICheckoutProcessManager _processManager;

    public PaymentFailedCheckoutHandler(ICheckoutProcessManager processManager)
        => _processManager = processManager;

    public override string EventType => "payment.failed";

    protected override Task HandleAsync(PaymentFailedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
        => _processManager.HandlePaymentFailedAsync(integrationEvent.OrderId, integrationEvent.Reason, cancellationToken);
}
