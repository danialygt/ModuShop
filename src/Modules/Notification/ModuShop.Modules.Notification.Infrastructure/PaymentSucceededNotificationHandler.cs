using System.Text.Json;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.Modules.Notification.Infrastructure;

public sealed class PaymentSucceededNotificationHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
{
    private readonly INotificationModuleApi _notifications;
    private readonly IOrderModuleApi _orders;

    public PaymentSucceededNotificationHandler(INotificationModuleApi notifications, IOrderModuleApi orders)
    {
        _notifications = notifications;
        _orders = orders;
    }

    public override string EventType => "payment.succeeded";

    protected override async Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var order = await _orders.GetOrderAsync(integrationEvent.OrderId, cancellationToken);
        if (order is null)
            return;

        var payload = JsonSerializer.Serialize(new
        {
            order.OrderId,
            integrationEvent.PaymentId,
            integrationEvent.Amount,
            integrationEvent.Currency
        });

        await _notifications.EnqueueAsync(
            order.CustomerId,
            channel: "Email",
            templateKey: "payment.succeeded",
            payloadJson: payload,
            cancellationToken);
    }
}
