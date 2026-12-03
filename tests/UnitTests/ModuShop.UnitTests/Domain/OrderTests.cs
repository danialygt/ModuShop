using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Order.Domain.Entities;
using ModuShop.Modules.Order.Domain.Enums;

namespace ModuShop.UnitTests.Domain;

public class OrderTests
{
    [Fact]
    public void Place_Creates_Seller_Groups_Per_Seller()
    {
        var sellerA = Guid.NewGuid();
        var sellerB = Guid.NewGuid();

        var order = CustomerOrder.Place(Guid.NewGuid(), Guid.NewGuid(),
        [
            new OrderLineSnapshot(Guid.NewGuid(), sellerA, "Phone", 1, Money.Of(100)),
            new OrderLineSnapshot(Guid.NewGuid(), sellerB, "Case", 2, Money.Of(20))
        ]);

        order.SellerGroups.Should().HaveCount(2);
        order.Status.Should().Be(OrderStatus.PendingPayment);
        order.TotalAmount.Amount.Should().Be(140m);
    }

    [Fact]
    public void Cancel_After_Complete_Fails()
    {
        var order = CustomerOrder.Place(Guid.NewGuid(), null,
        [
            new OrderLineSnapshot(Guid.NewGuid(), Guid.NewGuid(), "Item", 1, Money.Of(10))
        ]);
        order.MarkPaid();
        order.Confirm();
        order.Complete();

        var act = () => order.Cancel("too late");
        act.Should().Throw<DomainException>().Which.Code.Should().Be("order.invalid_transition");
    }
}
