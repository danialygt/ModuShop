
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Application.Abstractions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Application.Commands.CreateStockItem;

public sealed record CreateStockItemCommand(Guid ProductId, int InitialQuantity) : ICommand<Guid>;

public sealed class CreateStockItemCommandValidator : AbstractValidator<CreateStockItemCommand>
{
    public CreateStockItemCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.InitialQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateStockItemCommandHandler : ICommandHandler<CreateStockItemCommand, Guid>
{
    private readonly IStockItemRepository _repository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public CreateStockItemCommandHandler(IStockItemRepository repository, IInventoryUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateStockItemCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (existing is not null)
            return Result.Failure<Guid>("inventory.stock_exists", "Stock item already exists for product.");

        try
        {
            var stock = StockItem.Create(request.ProductId, request.InitialQuantity);
            await _repository.AddAsync(stock, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(stock.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
