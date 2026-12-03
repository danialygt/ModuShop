
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Cart.Application.Abstractions;

namespace ModuShop.Modules.Cart.Application.Commands.AddCartItem;

public sealed record AddCartItemCommand(
    Guid CartId,
    Guid ProductId,
    Guid SellerId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency) : ICommand;

public sealed class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(x => x.CartId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.SellerId).NotEmpty();
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
    }
}

public sealed class AddCartItemCommandHandler : ICommandHandler<AddCartItemCommand>
{
    private readonly IShoppingCartRepository _repository;
    private readonly ICartUnitOfWork _unitOfWork;

    public AddCartItemCommandHandler(IShoppingCartRepository repository, ICartUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await _repository.GetByIdAsync(request.CartId, cancellationToken);
        if (cart is null)
            return Result.Failure("cart.not_found", "Cart not found.");

        try
        {
            cart.AddItem(
                request.ProductId,
                request.SellerId,
                request.ProductName,
                request.Quantity,
                Money.Of(request.UnitPrice, request.Currency));
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
