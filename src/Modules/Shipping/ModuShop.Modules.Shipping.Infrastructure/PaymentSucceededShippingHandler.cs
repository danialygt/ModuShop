using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.Modules.Shipping.Infrastructure;

public sealed class PaymentSucceededShippingHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
{
    private readonly IOrderModuleApi _orders;
    private readonly IShippingModuleApi _shipping;

    public PaymentSucceededShippingHandler(IOrderModuleApi orders, IShippingModuleApi shipping)
    {
        _orders = orders;
        _shipping = shipping;
    }

    public override string EventType => "payment.succeeded";

    protected override async Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var order = await _orders.GetOrderAsync(integrationEvent.OrderId, cancellationToken);
        if (order is null)
            return;

        foreach (var sellerGroup in order.Items.GroupBy(i => i.SellerId))
        {
            await _shipping.CreateShipmentAsync(
                order.OrderId,
                sellerGroup.Key,
                sellerGroup.Select(i => i.ItemId).ToList(),
                cancellationToken);
        }
    }
}
