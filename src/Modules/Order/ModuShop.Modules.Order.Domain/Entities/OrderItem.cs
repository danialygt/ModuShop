
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;

namespace ModuShop.Modules.Order.Domain.Entities;

public sealed class OrderItem : Entity<Guid>
{
    private OrderItem()
    {
        UnitPrice = Money.Zero();
    }

    public Guid OrderId { get; private set; }
    public Guid SellerOrderGroupId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid SellerId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }

    public Money LineTotal => UnitPrice.Multiply(Quantity);

    internal static OrderItem Create(
        Guid orderId,
        Guid sellerOrderGroupId,
        Guid productId,
        Guid sellerId,
        string productName,
        int quantity,
        Money unitPrice)
    {
        if (quantity <= 0)
            throw new DomainException("order.invalid_quantity", "Quantity must be positive.");
        if (string.IsNullOrWhiteSpace(productName))
            throw new DomainException("order.product_name_required", "Product name snapshot is required.");

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            SellerOrderGroupId = sellerOrderGroupId,
            ProductId = productId,
            SellerId = sellerId,
            ProductName = productName.Trim(),
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }
}
