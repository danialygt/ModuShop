
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;

namespace ModuShop.Modules.Order.Domain.Entities;

public sealed class SellerOrderGroup : Entity<Guid>
{
    private readonly List<OrderItem> _items = [];

    private SellerOrderGroup()
    {
        Subtotal = Money.Zero();
    }

    public Guid OrderId { get; private set; }
    public Guid SellerId { get; private set; }
    public Money Subtotal { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    internal static SellerOrderGroup Create(Guid orderId, Guid sellerId, string currency)
    {
        if (sellerId == Guid.Empty)
            throw new DomainException("order.seller_required", "SellerId is required.");

        return new SellerOrderGroup
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            SellerId = sellerId,
            Subtotal = Money.Zero(currency)
        };
    }

    internal OrderItem AddItem(Guid productId, string productName, int quantity, Money unitPrice)
    {
        var item = OrderItem.Create(OrderId, Id, productId, SellerId, productName, quantity, unitPrice);
        _items.Add(item);
        Recalculate();
        return item;
    }

    internal void Recalculate()
    {
        if (_items.Count == 0)
        {
            Subtotal = Money.Zero(Subtotal.Currency);
            return;
        }

        Subtotal = _items.Aggregate(Money.Zero(_items[0].UnitPrice.Currency), (acc, i) => acc.Add(i.LineTotal));
    }
}
