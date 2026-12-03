
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;

namespace ModuShop.Modules.Cart.Domain.Entities;

public sealed class CartItem : Entity<Guid>
{
    private CartItem()
    {
        UnitPriceSnapshot = Money.Zero();
    }

    public Guid CartId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid SellerId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public Money UnitPriceSnapshot { get; private set; }

    public Money LineTotal => UnitPriceSnapshot.Multiply(Quantity);

    internal static CartItem Create(
        Guid cartId,
        Guid productId,
        Guid sellerId,
        string productName,
        int quantity,
        Money unitPrice)
    {
        if (productId == Guid.Empty)
            throw new DomainException("cart.product_required", "ProductId is required.");
        if (sellerId == Guid.Empty)
            throw new DomainException("cart.seller_required", "SellerId is required.");
        if (quantity <= 0)
            throw new DomainException("cart.invalid_quantity", "Quantity must be positive.");
        if (string.IsNullOrWhiteSpace(productName))
            throw new DomainException("cart.product_name_required", "Product name is required.");

        return new CartItem
        {
            Id = Guid.NewGuid(),
            CartId = cartId,
            ProductId = productId,
            SellerId = sellerId,
            ProductName = productName.Trim(),
            Quantity = quantity,
            UnitPriceSnapshot = unitPrice
        };
    }

    internal void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("cart.invalid_quantity", "Quantity must be positive.");
        Quantity += quantity;
    }

    internal void SetQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("cart.invalid_quantity", "Quantity must be positive.");
        Quantity = quantity;
    }

    internal void UpdatePriceSnapshot(Money unitPrice, string productName)
    {
        UnitPriceSnapshot = unitPrice;
        if (!string.IsNullOrWhiteSpace(productName))
            ProductName = productName.Trim();
    }
}
