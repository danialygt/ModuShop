
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Order.Application.Abstractions;
using ModuShop.Modules.Order.Domain.Entities;
using OrderAggregate = ModuShop.Modules.Order.Domain.Entities.CustomerOrder;

namespace ModuShop.Modules.Order.Application.Commands.PlaceOrder;

public sealed record PlaceOrderCommand(Guid CartId) : ICommand<Guid>;

public sealed class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.CartId).NotEmpty();
    }
}

public sealed class PlaceOrderCommandHandler : ICommandHandler<PlaceOrderCommand, Guid>
{
    private readonly ICartModuleApi _cartApi;
    private readonly IOrderRepository _orders;
    private readonly IOrderUnitOfWork _unitOfWork;

    public PlaceOrderCommandHandler(ICartModuleApi cartApi, IOrderRepository orders, IOrderUnitOfWork unitOfWork)
    {
        _cartApi = cartApi;
        _orders = orders;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var snapshot = await _cartApi.GetCartSnapshotAsync(request.CartId, cancellationToken);
        if (snapshot is null)
            return Result.Failure<Guid>("order.cart_not_found", "Cart not found.");
        if (snapshot.Items.Count == 0)
            return Result.Failure<Guid>("order.cart_empty", "Cart is empty.");

        try
        {
            var lines = snapshot.Items.Select(i => new OrderLineSnapshot(
                i.ProductId,
                i.SellerId,
                i.ProductName,
                i.Quantity,
                Money.Of(i.UnitPrice, i.Currency)));

            var order = CustomerOrder.Place(snapshot.CustomerId, snapshot.CartId, lines);
            await _orders.AddAsync(order, cancellationToken);

            await _unitOfWork.AddIntegrationEventAsync(
                new OrderPlacedIntegrationEvent(
                    order.Id,
                    order.CustomerId,
                    order.TotalAmount.Amount,
                    order.TotalAmount.Currency,
                    order.Items.Select(i => new OrderPlacedItemDto(
                        i.ProductId,
                        i.SellerId,
                        i.Quantity,
                        i.UnitPrice.Amount)).ToList()),
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _cartApi.ClearCartAsync(request.CartId, cancellationToken);
            return Result.Success(order.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
