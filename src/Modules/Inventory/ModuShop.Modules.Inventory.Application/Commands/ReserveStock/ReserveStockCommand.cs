using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Application.Abstractions;

namespace ModuShop.Modules.Inventory.Application.Commands.ReserveStock;

public sealed record ReserveStockCommand(
    Guid ProductId,
    int Quantity,
    Guid ReservationId,
    Guid? OrderId) : ICommand<Guid>;

public sealed class ReserveStockCommandValidator : AbstractValidator<ReserveStockCommand>
{
    public ReserveStockCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.ReservationId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}

public sealed class ReserveStockCommandHandler : ICommandHandler<ReserveStockCommand, Guid>
{
    private readonly IStockItemRepository _repository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public ReserveStockCommandHandler(IStockItemRepository repository, IInventoryUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(ReserveStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (stock is null)
            return Result.Failure<Guid>("inventory.stock_not_found", "Stock item not found for product.");

        try
        {
            var reservation = stock.Reserve(request.Quantity, request.ReservationId, request.OrderId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(reservation.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
        catch (Exception ex) when (ex.GetType().Name.Contains("DbUpdateConcurrency", StringComparison.Ordinal))
        {
            return Result.Failure<Guid>("inventory.concurrency_conflict", "Concurrent stock update detected. Retry the reservation.");
        }
    }
}
