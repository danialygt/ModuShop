using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Reporting.Domain.Events;

namespace ModuShop.Modules.Reporting.Domain.Entities;

/// <summary>
/// Local projection of paid order totals. Reporting never owns Order/Payment tables.
/// </summary>
public sealed class DailySalesSnapshot : AggregateRoot<Guid>
{
    private DailySalesSnapshot()
    {
    }

    public DateOnly DayUtc { get; private set; }
    public string Currency { get; private set; } = "IRR";
    public int PaidOrderCount { get; private set; }
    public decimal GrossAmount { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static DailySalesSnapshot Create(DateOnly dayUtc, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("reporting.currency_required", "Currency is required.");

        return new DailySalesSnapshot
        {
            Id = Guid.NewGuid(),
            DayUtc = dayUtc,
            Currency = currency.Trim().ToUpperInvariant(),
            PaidOrderCount = 0,
            GrossAmount = 0,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    public void ApplyPayment(Money amount)
    {
        if (!string.Equals(amount.Currency, Currency, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("reporting.currency_mismatch", "Payment currency does not match snapshot.");

        PaidOrderCount += 1;
        GrossAmount += amount.Amount;
        UpdatedAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new DailySalesUpdatedDomainEvent(Id, DayUtc, PaidOrderCount, GrossAmount, Currency));
    }
}
