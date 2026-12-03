using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;

namespace ModuShop.UnitTests;

public sealed class MoneyTests
{
    [Fact]
    public void Of_rounds_to_two_decimal_places_away_from_zero()
    {
        var money = Money.Of(10.005m, "IRR");

        money.Amount.Should().Be(10.01m);
        money.Currency.Should().Be("IRR");
    }

    [Fact]
    public void Add_and_subtract_same_currency()
    {
        var a = Money.Of(100, "IRR");
        var b = Money.Of(40.5m, "IRR");

        a.Add(b).Amount.Should().Be(140.5m);
        a.Subtract(b).Amount.Should().Be(59.5m);
    }

    [Fact]
    public void Multiply_scales_amount()
    {
        Money.Of(25, "IRR").Multiply(3).Amount.Should().Be(75m);
    }

    [Fact]
    public void Operations_with_mismatched_currency_throw()
    {
        var irr = Money.Of(10, "IRR");
        var usd = Money.Of(10, "USD");

        var act = () => irr.Add(usd);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("money.currency_mismatch");
    }

    [Fact]
    public void Equality_is_by_amount_and_currency()
    {
        Money.Of(10, "irr").Should().Be(Money.Of(10, "IRR"));
        Money.Of(10, "IRR").Should().NotBe(Money.Of(11, "IRR"));
    }
}
