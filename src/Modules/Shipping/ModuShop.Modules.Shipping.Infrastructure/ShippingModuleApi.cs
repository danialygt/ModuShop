using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Shipping.Domain.Entities;
using ModuShop.Modules.Shipping.Infrastructure.Persistence;

namespace ModuShop.Modules.Shipping.Infrastructure;

public sealed class ShippingModuleApi : IShippingModuleApi
{
    private readonly ShippingDbContext _db;

    public ShippingModuleApi(ShippingDbContext db) => _db = db;

    public async Task<Result<Guid>> CreateShipmentAsync(
        Guid orderId,
        Guid sellerId,
        IReadOnlyList<Guid> orderItemIds,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var shipment = Shipment.Create(orderId, sellerId, orderItemIds);
            await _db.Shipments.AddAsync(shipment, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(shipment.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
