using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Payment.Domain.Entities;
using ModuShop.Modules.Payment.Domain.Enums;

namespace ModuShop.UnitTests.Domain;

public class PaymentTests
{
    [Fact]
    public void Duplicate_Callback_Is_Ignored()
    {
        var payment = PaymentTransaction.Initiate(Guid.NewGuid(), Money.Of(50), "idem-1");
        payment.ApplyCallback(true, "gw-1");
        payment.ApplyCallback(false, "gw-2", "should be ignored");

        payment.Status.Should().Be(PaymentStatus.Succeeded);
        payment.GatewayReference.Should().Be("gw-1");
    }
}
