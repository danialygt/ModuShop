
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Cart.Application.Abstractions;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Application.Commands.CreateCart;

public sealed record CreateCartCommand(Guid CustomerId) : ICommand<Guid>;

public sealed class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
    }
}

public sealed class CreateCartCommandHandler : ICommandHandler<CreateCartCommand, Guid>
{
    private readonly IShoppingCartRepository _repository;
    private readonly ICartUnitOfWork _unitOfWork;

    public CreateCartCommandHandler(IShoppingCartRepository repository, ICartUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetActiveByCustomerIdAsync(request.CustomerId, cancellationToken);
        if (existing is not null)
            return Result.Success(existing.Id);

        var cart = ShoppingCart.Create(request.CustomerId);
        await _repository.AddAsync(cart, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(cart.Id);
    }
}
