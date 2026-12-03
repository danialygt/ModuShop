using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IInventoryModuleApi : IModuleApi
{
    Task<Result<Guid>> ReserveAsync(Guid productId, int quantity, Guid reservationId, Guid? orderId, CancellationToken cancellationToken = default);
    Task<Result> ReleaseAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<Result> CommitAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<InventoryStatusDto?> GetStatusAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<int> ExpireDueReservationsAsync(DateTime utcNow, CancellationToken cancellationToken = default);
}

public sealed record InventoryStatusDto(Guid ProductId, int QuantityOnHand, int QuantityReserved, int QuantityAvailable);
