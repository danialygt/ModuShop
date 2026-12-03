using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Promotion.Domain.Entities;

namespace ModuShop.UnitTests;

public sealed class PromotionDiscountTests
{
    [Fact]
    public void Percentage_discount_calculates_correctly()
    {
        var promo = PromotionRoot.CreatePercentage("Spring", "SPRING10", percent: 10);
        var total = Money.Of(200_000);

        promo.CalculateDiscount(total).Amount.Should().Be(20_000m);
        promo.Apply(total).Amount.Should().Be(180_000m);
    }

    [Fact]
    public void Percentage_respects_maximum_discount_cap()
    {
        var promo = PromotionRoot.CreatePercentage(
            "Cap",
            "CAP5",
            percent: 50,
            maximumDiscountAmount: Money.Of(5_000));

        promo.CalculateDiscount(Money.Of(100_000)).Amount.Should().Be(5_000m);
    }

    [Fact]
    public void Fixed_amount_discount()
    {
        var promo = PromotionRoot.CreateFixedAmount("Flat", "FLAT20", Money.Of(20_000));

        promo.CalculateDiscount(Money.Of(80_000)).Amount.Should().Be(20_000m);
    }

    [Fact]
    public void Below_minimum_order_yields_zero_discount()
    {
        var promo = PromotionRoot.CreatePercentage(
            "Min",
            "MIN",
            percent: 15,
            minimumOrderAmount: Money.Of(100_000));

        promo.CalculateDiscount(Money.Of(50_000)).Amount.Should().Be(0m);
    }

    [Fact]
    public void Discount_cannot_exceed_order_total()
    {
        var promo = PromotionRoot.CreateFixedAmount("Big", "BIG", Money.Of(500_000));

        promo.CalculateDiscount(Money.Of(100_000)).Amount.Should().Be(100_000m);
        promo.Apply(Money.Of(100_000)).Amount.Should().Be(0m);
    }
}
