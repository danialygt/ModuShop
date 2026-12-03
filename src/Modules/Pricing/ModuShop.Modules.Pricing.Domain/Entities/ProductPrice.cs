
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Pricing.Domain.Events;

namespace ModuShop.Modules.Pricing.Domain.Entities;

public sealed class ProductPrice : AggregateRoot<Guid>
{
    private readonly List<PriceHistoryEntry> _history = [];

    private ProductPrice()
    {
        Amount = Money.Zero();
    }

    public Guid ProductId { get; private set; }
    public Money Amount { get; private set; }
    public DateTime ValidFromUtc { get; private set; }
    public DateTime? ValidToUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public IReadOnlyCollection<PriceHistoryEntry> History => _history.AsReadOnly();

    public bool IsEffectiveAt(DateTime utcNow)
        => ValidFromUtc <= utcNow && (ValidToUtc is null || ValidToUtc > utcNow);

    public static ProductPrice Create(Guid productId, Money amount, DateTime? validFromUtc = null, DateTime? validToUtc = null)
    {
        if (productId == Guid.Empty)
            throw new DomainException("pricing.product_required", "ProductId is required.");
        if (amount.Amount < 0)
            throw new DomainException("pricing.amount_invalid", "Price amount cannot be negative.");

        var from = validFromUtc ?? DateTime.UtcNow;
        if (validToUtc is not null && validToUtc <= from)
            throw new DomainException("pricing.invalid_effective_window", "ValidTo must be after ValidFrom.");

        var price = new ProductPrice
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Amount = amount,
            ValidFromUtc = from,
            ValidToUtc = validToUtc,
            CreatedAtUtc = DateTime.UtcNow
        };

        price._history.Add(PriceHistoryEntry.Create(price.Id, amount, from, validToUtc));
        price.RaiseDomainEvent(new ProductPriceCreatedDomainEvent(price.Id, productId, amount.Amount, amount.Currency));
        return price;
    }

    public void ChangePrice(Money newAmount, DateTime? validFromUtc = null, DateTime? validToUtc = null)
    {
        if (newAmount.Amount < 0)
            throw new DomainException("pricing.amount_invalid", "Price amount cannot be negative.");
        if (!newAmount.Currency.Equals(Amount.Currency, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("pricing.currency_mismatch", "Cannot change currency of an existing product price.");

        var from = validFromUtc ?? DateTime.UtcNow;
        if (validToUtc is not null && validToUtc <= from)
            throw new DomainException("pricing.invalid_effective_window", "ValidTo must be after ValidFrom.");

        var open = _history.FirstOrDefault(h => h.ValidToUtc is null);
        open?.Close(from);

        Amount = newAmount;
        ValidFromUtc = from;
        ValidToUtc = validToUtc;
        _history.Add(PriceHistoryEntry.Create(Id, newAmount, from, validToUtc));
        RaiseDomainEvent(new ProductPriceChangedDomainEvent(Id, ProductId, newAmount.Amount, newAmount.Currency, from));
    }

    public void End(DateTime validToUtc)
    {
        if (validToUtc <= ValidFromUtc)
            throw new DomainException("pricing.invalid_effective_window", "ValidTo must be after ValidFrom.");

        ValidToUtc = validToUtc;
        var open = _history.FirstOrDefault(h => h.ValidToUtc is null);
        open?.Close(validToUtc);
    }
}
