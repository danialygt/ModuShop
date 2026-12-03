using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Application.Abstractions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Application.Commands.CreateInventory;

public sealed record CreateInventoryCommand(string Name) : ICommand<Guid>;

public sealed class CreateInventoryCommandValidator : AbstractValidator<CreateInventoryCommand>
{
    public CreateInventoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateInventoryCommandHandler : ICommandHandler<CreateInventoryCommand, Guid>
{
    private readonly IInventoryRepository _repository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public CreateInventoryCommandHandler(IInventoryRepository repository, IInventoryUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateInventoryCommand request, CancellationToken cancellationToken)
    {
        var entity = InventoryRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
