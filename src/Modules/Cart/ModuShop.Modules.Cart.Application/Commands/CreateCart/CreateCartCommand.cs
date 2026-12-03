using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Cart.Application.Abstractions;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Application.Commands.CreateCart;

public sealed record CreateCartCommand(string Name) : ICommand<Guid>;

public sealed class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateCartCommandHandler : ICommandHandler<CreateCartCommand, Guid>
{
    private readonly ICartRepository _repository;
    private readonly ICartUnitOfWork _unitOfWork;

    public CreateCartCommandHandler(ICartRepository repository, ICartUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var entity = CartRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
