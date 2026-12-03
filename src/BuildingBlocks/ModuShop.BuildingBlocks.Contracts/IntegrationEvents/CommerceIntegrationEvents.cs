namespace ModuShop.BuildingBlocks.Contracts.IntegrationEvents;

public sealed record OrderPlacedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderPlacedItemDto> Items) : IntegrationEventBase
{
    public override string EventType => "order.placed";
}

public sealed record OrderPlacedItemDto(Guid ProductId, Guid SellerId, int Quantity, decimal UnitPrice);

public sealed record PaymentSucceededIntegrationEvent(
    Guid PaymentId,
    Guid OrderId,
    decimal Amount,
    string Currency,
    string GatewayReference) : IntegrationEventBase
{
    public override string EventType => "payment.succeeded";
}

public sealed record PaymentFailedIntegrationEvent(
    Guid PaymentId,
    Guid OrderId,
    string Reason) : IntegrationEventBase
{
    public override string EventType => "payment.failed";
}

public sealed record InventoryReservedIntegrationEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity,
    Guid? OrderId) : IntegrationEventBase
{
    public override string EventType => "inventory.reserved";
}

public sealed record InventoryReleasedIntegrationEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity) : IntegrationEventBase
{
    public override string EventType => "inventory.released";
}

public sealed record ProductPublishedIntegrationEvent(
    Guid ProductId,
    Guid SellerId,
    string Name) : IntegrationEventBase
{
    public override string EventType => "catalog.product_published";
}

public sealed record ReturnApprovedIntegrationEvent(
    Guid ReturnId,
    Guid OrderId,
    Guid CustomerId,
    decimal RefundAmount,
    string Currency) : IntegrationEventBase
{
    public override string EventType => "returning.approved";
}

public sealed record NotificationRequestedIntegrationEvent(
    Guid UserId,
    string Channel,
    string TemplateKey,
    string PayloadJson) : IntegrationEventBase
{
    public override string EventType => "notification.requested";
}
