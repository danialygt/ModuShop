using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Domain.ValueObjects;

/// <summary>
/// Monetary amount with fixed scale. Never use floating-point for money.
/// </summary>
public sealed class Money : ValueObject
{
    public const int Scale = 2;

    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = decimal.Round(amount, Scale, MidpointRounding.AwayFromZero);
        Currency = currency;
    }

    public static Money Of(decimal amount, string currency = "IRR")
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("money.currency_required", "Currency is required.");

        return new Money(amount, currency.ToUpperInvariant());
    }

    public static Money Zero(string currency = "IRR") => Of(0, currency);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return Of(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return Of(Amount - other.Amount, Currency);
    }

    public Money Multiply(decimal factor) => Of(Amount * factor, Currency);

    public bool IsGreaterThan(Money other)
    {
        EnsureSameCurrency(other);
        return Amount > other.Amount;
    }

    public bool IsGreaterThanOrEqual(Money other)
    {
        EnsureSameCurrency(other);
        return Amount >= other.Amount;
    }

    private void EnsureSameCurrency(Money other)
    {
        if (!Currency.Equals(other.Currency, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("money.currency_mismatch", $"Currency mismatch: {Currency} vs {other.Currency}");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:F2} {Currency}";
}
