using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Shipping.Domain.Events;

namespace ModuShop.Modules.Shipping.Domain.Entities;

public enum ShipmentStatus
{
    Created = 0,
    PickedUp = 1,
    InTransit = 2,
    Delivered = 3,
    Cancelled = 4
}

/// <summary>
/// Seller-specific shipment. One customer order can produce multiple independent shipments.
/// </summary>
public sealed class Shipment : AggregateRoot<Guid>
{
    private Shipment()
    {
    }

    public Guid OrderId { get; private set; }
    public Guid SellerId { get; private set; }
    public ShipmentStatus Status { get; private set; }
    public string? TrackingNumber { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? DeliveredAtUtc { get; private set; }
    public string OrderItemIdsJson { get; private set; } = "[]";

    public IReadOnlyCollection<Guid> OrderItemIds =>
        System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(OrderItemIdsJson) ?? [];

    public static Shipment Create(Guid orderId, Guid sellerId, IEnumerable<Guid> orderItemIds)
    {
        if (orderId == Guid.Empty || sellerId == Guid.Empty)
            throw new DomainException("shipping.ids_required", "OrderId and SellerId are required.");

        var items = orderItemIds.Distinct().ToList();
        if (items.Count == 0)
            throw new DomainException("shipping.items_required", "Shipment needs at least one order item.");

        var shipment = new Shipment
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            SellerId = sellerId,
            Status = ShipmentStatus.Created,
            CreatedAtUtc = DateTime.UtcNow,
            OrderItemIdsJson = System.Text.Json.JsonSerializer.Serialize(items)
        };
        shipment.RaiseDomainEvent(new ShipmentCreatedDomainEvent(shipment.Id, orderId, sellerId));
        return shipment;
    }

    public void MarkInTransit(string trackingNumber)
    {
        if (Status is ShipmentStatus.Delivered or ShipmentStatus.Cancelled)
            throw new DomainException("shipping.invalid_transition", $"Cannot move shipment from {Status}.");

        if (string.IsNullOrWhiteSpace(trackingNumber))
            throw new DomainException("shipping.tracking_required", "Tracking number is required.");

        TrackingNumber = trackingNumber.Trim();
        Status = ShipmentStatus.InTransit;
    }

    public void ConfirmDelivery()
    {
        if (Status != ShipmentStatus.InTransit)
            throw new DomainException("shipping.invalid_transition", "Only in-transit shipments can be delivered.");

        Status = ShipmentStatus.Delivered;
        DeliveredAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new ShipmentDeliveredDomainEvent(Id, OrderId));
    }
}
