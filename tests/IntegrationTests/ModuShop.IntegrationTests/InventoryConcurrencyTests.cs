using FluentAssertions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Inventory.Domain.Entities;
using ModuShop.Modules.Inventory.Infrastructure.Persistence;
using Moq;
using Testcontainers.MsSql;

namespace ModuShop.IntegrationTests;

/// <summary>
/// Integration stub: two concurrent reservations against the same stock row;
/// optimistic concurrency / domain rules ensure only one succeeds when available qty is 1.
/// Marked with Docker trait / DockerFact so machines without Docker skip cleanly.
/// </summary>
[Trait("Category", "Docker")]
[Trait("Category", "RequiresDocker")]
public sealed class InventoryConcurrencyTests : IAsyncLifetime
{
    private MsSqlContainer? _container;

    public async Task InitializeAsync()
    {
        if (!DockerAvailability.IsAvailable)
            return;

        _container = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("Your_password123")
            .Build();

        await _container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
            await _container.DisposeAsync();
    }

    [DockerFact]
    public async Task Two_concurrent_reservations_only_one_succeeds()
    {
        _container.Should().NotBeNull();
        var connectionString = _container!.GetConnectionString();
        var productId = Guid.NewGuid();

        await using (var setup = CreateContext(connectionString))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.StockItems.Add(StockItem.Create(productId, initialQuantity: 1));
            await setup.SaveChangesAsync();
        }

        var reservationA = Guid.NewGuid();
        var reservationB = Guid.NewGuid();

        async Task<bool> TryReserveAsync(Guid reservationId)
        {
            try
            {
                await using var db = CreateContext(connectionString);
                var item = await db.StockItems
                    .Include(x => x.Reservations)
                    .SingleAsync(x => x.ProductId == productId);
                item.Reserve(quantity: 1, reservationId, orderId: null);
                await db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
            catch (ModuShop.BuildingBlocks.Domain.Abstractions.DomainException)
            {
                return false;
            }
        }

        var results = await Task.WhenAll(TryReserveAsync(reservationA), TryReserveAsync(reservationB));

        results.Count(x => x).Should().Be(1);

        await using var verify = CreateContext(connectionString);
        var stock = await verify.StockItems.SingleAsync(x => x.ProductId == productId);
        stock.QuantityReserved.Should().Be(1);
        stock.QuantityAvailable.Should().Be(0);
    }

    private static InventoryDbContext CreateContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        var publisher = new Mock<IPublisher>();
        return new InventoryDbContext(options, publisher.Object);
    }
}
