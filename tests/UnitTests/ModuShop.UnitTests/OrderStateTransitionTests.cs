using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Order.Domain.Entities;
using ModuShop.Modules.Order.Domain.Enums;

namespace ModuShop.UnitTests;

public sealed class OrderStateTransitionTests
{
    [Fact]
    public void Happy_path_pending_payment_to_completed()
    {
        var order = CreatePendingOrder();

        order.MarkPaid();
        order.Status.Should().Be(OrderStatus.Paid);

        order.Confirm();
        order.Status.Should().Be(OrderStatus.Confirmed);

        order.Complete();
        order.Status.Should().Be(OrderStatus.Completed);
    }

    [Fact]
    public void Confirm_from_pending_payment_marks_paid_then_confirmed()
    {
        var order = CreatePendingOrder();

        order.Confirm();

        order.Status.Should().Be(OrderStatus.Confirmed);
        order.PaidAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void Cannot_mark_paid_twice()
    {
        var order = CreatePendingOrder();
        order.MarkPaid();

        var act = () => order.MarkPaid();

        act.Should().Throw<DomainException>().Which.Code.Should().Be("order.invalid_transition");
    }

    [Fact]
    public void Cancel_from_pending_payment_is_allowed()
    {
        var order = CreatePendingOrder();

        order.Cancel("payment abandoned");

        order.Status.Should().Be(OrderStatus.Cancelled);
        order.CancellationReason.Should().Be("payment abandoned");
    }

    [Fact]
    public void Cannot_cancel_completed_order()
    {
        var order = CreatePendingOrder();
        order.Confirm();
        order.Complete();

        var act = () => order.Cancel("too late");

        act.Should().Throw<DomainException>().Which.Code.Should().Be("order.invalid_transition");
    }

    [Fact]
    public void Cannot_place_empty_order()
    {
        var act = () => CustomerOrder.Place(Guid.NewGuid(), Guid.NewGuid(), Array.Empty<OrderLineSnapshot>());

        act.Should().Throw<DomainException>().Which.Code.Should().Be("order.empty");
    }

    private static CustomerOrder CreatePendingOrder()
    {
        return CustomerOrder.Place(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [
                new OrderLineSnapshot(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    "Demo Product",
                    2,
                    Money.Of(50_000))
            ]);
    }
}
