using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.UnitTests;

public sealed class InventoryReservationTests
{
    [Fact]
    public void Reserve_decreases_available_quantity()
    {
        var inventory = StockItem.Create(Guid.NewGuid(), initialQuantity: 5);
        var reservationId = Guid.NewGuid();

        inventory.Reserve(quantity: 3, reservationId, orderId: null);

        inventory.QuantityOnHand.Should().Be(5);
        inventory.QuantityReserved.Should().Be(3);
        inventory.QuantityAvailable.Should().Be(2);
    }

    [Fact]
    public void Reserve_throws_when_overselling()
    {
        var inventory = StockItem.Create(Guid.NewGuid(), initialQuantity: 2);

        var act = () => inventory.Reserve(quantity: 3, Guid.NewGuid(), orderId: null);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("inventory.insufficient_stock");
        inventory.QuantityReserved.Should().Be(0);
    }

    [Fact]
    public void Second_reservation_fails_when_first_consumed_availability()
    {
        var inventory = StockItem.Create(Guid.NewGuid(), initialQuantity: 1);

        inventory.Reserve(1, Guid.NewGuid(), null);

        var act = () => inventory.Reserve(1, Guid.NewGuid(), null);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("inventory.insufficient_stock");
    }

    [Fact]
    public void Release_returns_stock_to_available()
    {
        var inventory = StockItem.Create(Guid.NewGuid(), 4);
        var reservationId = Guid.NewGuid();
        inventory.Reserve(2, reservationId, null);

        inventory.Release(reservationId);

        inventory.QuantityReserved.Should().Be(0);
        inventory.QuantityAvailable.Should().Be(4);
    }

    [Fact]
    public void Commit_reduces_on_hand_and_reserved()
    {
        var inventory = StockItem.Create(Guid.NewGuid(), 4);
        var reservationId = Guid.NewGuid();
        inventory.Reserve(2, reservationId, null);

        inventory.Commit(reservationId);

        inventory.QuantityOnHand.Should().Be(2);
        inventory.QuantityReserved.Should().Be(0);
        inventory.QuantityAvailable.Should().Be(2);
    }

    [Fact]
    public void Reserve_is_idempotent_for_same_reservation_id()
    {
        var inventory = StockItem.Create(Guid.NewGuid(), 2);
        var reservationId = Guid.NewGuid();

        var first = inventory.Reserve(1, reservationId, null);
        var second = inventory.Reserve(1, reservationId, null);

        second.Id.Should().Be(first.Id);
        inventory.QuantityReserved.Should().Be(1);
    }
}
