using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Application.Abstractions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Infrastructure;

public sealed class InventoryModuleApi : IInventoryModuleApi
{
    private readonly IStockItemRepository _repository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public InventoryModuleApi(IStockItemRepository repository, IInventoryUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> ReserveAsync(
        Guid productId,
        int quantity,
        Guid reservationId,
        Guid? orderId,
        CancellationToken cancellationToken = default)
    {
        var stock = await _repository.GetByProductIdAsync(productId, cancellationToken);
        if (stock is null)
            return Result.Failure<Guid>("inventory.stock_not_found", "Stock item not found.");

        try
        {
            var reservation = stock.Reserve(quantity, reservationId, orderId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(reservation.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }

    public async Task<Result> ReleaseAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        var stock = await _repository.GetByReservationIdAsync(reservationId, cancellationToken);
        if (stock is null)
            return Result.Failure("inventory.reservation_not_found", "Reservation not found.");

        stock.Release(reservationId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> CommitAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        var stock = await _repository.GetByReservationIdAsync(reservationId, cancellationToken);
        if (stock is null)
            return Result.Failure("inventory.reservation_not_found", "Reservation not found.");

        try
        {
            stock.Commit(reservationId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }

    public async Task<InventoryStatusDto?> GetStatusAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var stock = await _repository.GetByProductIdAsync(productId, cancellationToken);
        return stock is null
            ? null
            : new InventoryStatusDto(stock.ProductId, stock.QuantityOnHand, stock.QuantityReserved, stock.QuantityAvailable);
    }

    public async Task<int> ExpireDueReservationsAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        var items = await _repository.ListWithExpiredReservationsAsync(utcNow, cancellationToken);
        var expired = 0;
        foreach (var stock in items)
        {
            var before = stock.QuantityReserved;
            stock.ExpireReservations(utcNow);
            expired += before - stock.QuantityReserved;
        }

        if (expired > 0)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return expired;
    }
}
