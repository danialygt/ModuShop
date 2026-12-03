using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Promotion.Domain.Events;

namespace ModuShop.Modules.Promotion.Domain.Entities;

public enum DiscountType
{
    Percentage = 0,
    FixedAmount = 1
}

/// <summary>
/// Simple promotion rules for educational discount calculation.
/// </summary>
public sealed class PromotionRoot : AggregateRoot<Guid>
{
    private PromotionRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    public Money? MinimumOrderAmount { get; private set; }
    public Money? MaximumDiscountAmount { get; private set; }
    public int? UsageLimit { get; private set; }
    public int UsageCount { get; private set; }
    public DateTime? ExpiresAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static PromotionRoot CreatePercentage(
        string name,
        string code,
        decimal percent,
        Money? minimumOrderAmount = null,
        Money? maximumDiscountAmount = null)
    {
        if (percent is <= 0 or > 100)
            throw new DomainException("promotion.percent_invalid", "Percentage must be between 0 and 100 exclusive of 0.");

        return CreateCore(name, code, DiscountType.Percentage, percent, minimumOrderAmount, maximumDiscountAmount);
    }

    public static PromotionRoot CreateFixedAmount(
        string name,
        string code,
        Money amount,
        Money? minimumOrderAmount = null)
    {
        if (amount.Amount <= 0)
            throw new DomainException("promotion.amount_invalid", "Fixed discount must be positive.");

        return CreateCore(name, code, DiscountType.FixedAmount, amount.Amount, minimumOrderAmount, maximumDiscountAmount: null, currency: amount.Currency);
    }

    public static PromotionRoot Create(string name) =>
        CreatePercentage(name, name.Trim().ToUpperInvariant(), 10);

    public void ConfigureLimits(int? usageLimit, DateTime? expiresAtUtc)
    {
        if (usageLimit is < 1)
            throw new DomainException("promotion.usage_limit_invalid", "Usage limit must be at least 1.");
        UsageLimit = usageLimit;
        ExpiresAtUtc = expiresAtUtc;
    }

    public void Redeem()
    {
        EnsureRedeemable();
        UsageCount += 1;
        if (UsageLimit is not null && UsageCount >= UsageLimit)
            Status = "Exhausted";
    }

    public Money CalculateDiscount(Money orderTotal)
    {
        EnsureRedeemable();
        if (orderTotal.Amount < 0)
            throw new DomainException("promotion.order_total_invalid", "Order total cannot be negative.");

        if (MinimumOrderAmount is not null && !orderTotal.IsGreaterThanOrEqual(MinimumOrderAmount))
            return Money.Zero(orderTotal.Currency);

        Money discount = DiscountType switch
        {
            DiscountType.Percentage => orderTotal.Multiply(DiscountValue / 100m),
            DiscountType.FixedAmount => Money.Of(DiscountValue, orderTotal.Currency),
            _ => throw new DomainException("promotion.type_unsupported", "Unsupported discount type.")
        };

        if (MaximumDiscountAmount is not null && discount.IsGreaterThan(MaximumDiscountAmount))
            discount = MaximumDiscountAmount;

        if (discount.IsGreaterThan(orderTotal))
            discount = orderTotal;

        return discount;
    }

    public Money Apply(Money orderTotal) => orderTotal.Subtract(CalculateDiscount(orderTotal));

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new PromotionDeactivatedDomainEvent(Id));
    }

    private void EnsureRedeemable()
    {
        if (Status != "Active")
            throw new DomainException("promotion.inactive", "Promotion is not active.");
        if (ExpiresAtUtc is not null && ExpiresAtUtc <= DateTime.UtcNow)
            throw new DomainException("promotion.expired", "Promotion has expired.");
        if (UsageLimit is not null && UsageCount >= UsageLimit)
            throw new DomainException("promotion.usage_exhausted", "Promotion usage limit reached.");
    }

    private static PromotionRoot CreateCore(
        string name,
        string code,
        DiscountType type,
        decimal value,
        Money? minimumOrderAmount,
        Money? maximumDiscountAmount,
        string? currency = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("promotion.name_required", "Name is required.");
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("promotion.code_required", "Code is required.");

        _ = currency;

        var entity = new PromotionRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Status = "Active",
            DiscountType = type,
            DiscountValue = value,
            MinimumOrderAmount = minimumOrderAmount,
            MaximumDiscountAmount = maximumDiscountAmount,
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new PromotionCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }
}
