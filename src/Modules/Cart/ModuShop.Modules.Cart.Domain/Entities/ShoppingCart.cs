
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Cart.Domain.Events;

namespace ModuShop.Modules.Cart.Domain.Entities;

public sealed class ShoppingCart : AggregateRoot<Guid>
{
    private readonly List<CartItem> _items = [];

    private ShoppingCart()
    {
        TotalAmount = Money.Zero();
    }

    public Guid CustomerId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public Money TotalAmount { get; private set; }
    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    public static ShoppingCart Create(Guid customerId, TimeSpan? lifetime = null)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("cart.customer_required", "CustomerId is required.");

        var cart = new ShoppingCart
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.Add(lifetime ?? TimeSpan.FromHours(24)),
            TotalAmount = Money.Zero()
        };

        cart.RaiseDomainEvent(new CartCreatedDomainEvent(cart.Id, customerId));
        return cart;
    }

    public CartItem AddItem(Guid productId, Guid sellerId, string productName, int quantity, Money unitPrice)
    {
        EnsureActive();

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.IncreaseQuantity(quantity);
            existing.UpdatePriceSnapshot(unitPrice, productName);
            Recalculate();
            RaiseDomainEvent(new CartItemAddedDomainEvent(Id, productId, existing.Quantity));
            return existing;
        }

        var item = CartItem.Create(Id, productId, sellerId, productName, quantity, unitPrice);
        _items.Add(item);
        Recalculate();
        RaiseDomainEvent(new CartItemAddedDomainEvent(Id, productId, quantity));
        return item;
    }

    public void UpdateItemQuantity(Guid productId, int quantity)
    {
        EnsureActive();
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new DomainException("cart.item_not_found", "Cart item not found.");

        if (quantity == 0)
        {
            _items.Remove(item);
        }
        else
        {
            item.SetQuantity(quantity);
        }

        Recalculate();
    }

    public void RemoveItem(Guid productId)
    {
        EnsureActive();
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            return;
        _items.Remove(item);
        Recalculate();
    }

    public void Recalculate()
    {
        if (_items.Count == 0)
        {
            TotalAmount = Money.Zero(TotalAmount.Currency);
        }
        else
        {
            var currency = _items[0].UnitPriceSnapshot.Currency;
            TotalAmount = _items.Aggregate(Money.Zero(currency), (acc, item) => acc.Add(item.LineTotal));
        }

        RaiseDomainEvent(new CartRecalculatedDomainEvent(Id, TotalAmount.Amount, TotalAmount.Currency));
    }

    public void ExtendExpiration(TimeSpan lifetime)
    {
        EnsureActive();
        ExpiresAtUtc = DateTime.UtcNow.Add(lifetime);
    }

    public void MarkExpired()
    {
        if (!IsExpired)
            ExpiresAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new CartExpiredDomainEvent(Id));
    }

    public void Clear()
    {
        _items.Clear();
        Recalculate();
        RaiseDomainEvent(new CartClearedDomainEvent(Id));
    }

    private void EnsureActive()
    {
        if (IsExpired)
            throw new DomainException("cart.expired", "Shopping cart has expired.");
    }
}
