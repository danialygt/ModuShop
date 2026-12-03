using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class StockItemTests
{
    [Fact]
    public void Reserve_Last_Item_Succeeds_Once()
    {
        var stock = StockItem.Create(Guid.NewGuid(), 1);
        var firstId = Guid.NewGuid();
        var secondId = Guid.NewGuid();

        stock.Reserve(1, firstId, Guid.NewGuid());
        var act = () => stock.Reserve(1, secondId, Guid.NewGuid());

        act.Should().Throw<DomainException>().Which.Code.Should().Be("inventory.insufficient_stock");
        stock.QuantityAvailable.Should().Be(0);
        stock.QuantityReserved.Should().Be(1);
    }

    [Fact]
    public void Reserve_Is_Idempotent_For_Same_ReservationId()
    {
        var stock = StockItem.Create(Guid.NewGuid(), 5);
        var reservationId = Guid.NewGuid();

        var first = stock.Reserve(2, reservationId, null);
        var second = stock.Reserve(2, reservationId, null);

        first.Id.Should().Be(second.Id);
        stock.QuantityReserved.Should().Be(2);
    }

    [Fact]
    public void Release_Then_Another_Customer_Can_Reserve()
    {
        var stock = StockItem.Create(Guid.NewGuid(), 1);
        var reservationId = Guid.NewGuid();
        stock.Reserve(1, reservationId, null);
        stock.Release(reservationId);

        stock.Reserve(1, Guid.NewGuid(), null);
        stock.QuantityAvailable.Should().Be(0);
    }

    [Fact]
    public void Commit_Deducts_OnHand()
    {
        var stock = StockItem.Create(Guid.NewGuid(), 3);
        var reservationId = Guid.NewGuid();
        stock.Reserve(2, reservationId, null);
        stock.Commit(reservationId);

        stock.QuantityOnHand.Should().Be(1);
        stock.QuantityReserved.Should().Be(0);
    }
}
