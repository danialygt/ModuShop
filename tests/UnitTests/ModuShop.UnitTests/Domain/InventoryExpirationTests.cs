using FluentAssertions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class InventoryExpirationTests
{
    [Fact]
    public void ExpireReservations_releases_due_active_reservations()
    {
        var stock = StockItem.Create(Guid.NewGuid(), 10);
        var reservationId = Guid.NewGuid();
        stock.Reserve(3, reservationId, orderId: null, expiresAtUtc: DateTime.UtcNow.AddMinutes(-1));

        stock.ExpireReservations(DateTime.UtcNow);

        stock.QuantityReserved.Should().Be(0);
        stock.QuantityAvailable.Should().Be(10);
        stock.Reservations.Single().Status.Should().Be(ReservationStatus.Released);
    }
}
