using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IShippingModuleApi : IModuleApi
{
    Task<Result<Guid>> CreateShipmentAsync(
        Guid orderId,
        Guid sellerId,
        IReadOnlyList<Guid> orderItemIds,
        CancellationToken cancellationToken = default);
}
