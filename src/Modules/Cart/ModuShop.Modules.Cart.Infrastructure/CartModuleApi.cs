
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Cart.Application.Abstractions;

namespace ModuShop.Modules.Cart.Infrastructure;

public sealed class CartModuleApi : ICartModuleApi
{
    private readonly IShoppingCartRepository _repository;
    private readonly ICartUnitOfWork _unitOfWork;

    public CartModuleApi(IShoppingCartRepository repository, ICartUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CartSnapshotDto?> GetCartSnapshotAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        var cart = await _repository.GetByIdAsync(cartId, cancellationToken);
        if (cart is null)
            return null;

        return new CartSnapshotDto(
            cart.Id,
            cart.CustomerId,
            cart.ExpiresAtUtc,
            cart.Items.Select(i => new CartSnapshotItemDto(
                i.ProductId,
                i.SellerId,
                i.ProductName,
                i.Quantity,
                i.UnitPriceSnapshot.Amount,
                i.UnitPriceSnapshot.Currency)).ToList(),
            cart.TotalAmount.Amount,
            cart.TotalAmount.Currency);
    }

    public async Task<Result> ClearCartAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        var cart = await _repository.GetByIdAsync(cartId, cancellationToken);
        if (cart is null)
            return Result.Failure("cart.not_found", "Cart not found.");

        cart.Clear();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
