
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;

namespace ModuShop.Modules.Pricing.Domain.Entities;

public sealed class PriceHistoryEntry : Entity<Guid>
{
    private PriceHistoryEntry()
    {
        Amount = Money.Zero();
    }

    public Guid ProductPriceId { get; private set; }
    public Money Amount { get; private set; }
    public DateTime ValidFromUtc { get; private set; }
    public DateTime? ValidToUtc { get; private set; }
    public DateTime RecordedAtUtc { get; private set; }

    internal static PriceHistoryEntry Create(Guid productPriceId, Money amount, DateTime validFromUtc, DateTime? validToUtc)
    {
        return new PriceHistoryEntry
        {
            Id = Guid.NewGuid(),
            ProductPriceId = productPriceId,
            Amount = amount,
            ValidFromUtc = validFromUtc,
            ValidToUtc = validToUtc,
            RecordedAtUtc = DateTime.UtcNow
        };
    }

    internal void Close(DateTime validToUtc) => ValidToUtc = validToUtc;
}
