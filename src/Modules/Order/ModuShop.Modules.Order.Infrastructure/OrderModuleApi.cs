
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Order.Application.Abstractions;
using ContractOrderDto = ModuShop.BuildingBlocks.Contracts.ModuleApis.OrderDto;
using ContractOrderItemDto = ModuShop.BuildingBlocks.Contracts.ModuleApis.OrderItemDto;

namespace ModuShop.Modules.Order.Infrastructure;

public sealed class OrderModuleApi : IOrderModuleApi
{
    private readonly IOrderRepository _orders;
    private readonly IOrderUnitOfWork _unitOfWork;

    public OrderModuleApi(IOrderRepository orders, IOrderUnitOfWork unitOfWork)
    {
        _orders = orders;
        _unitOfWork = unitOfWork;
    }

    public async Task<ContractOrderDto?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return null;

        return new ContractOrderDto(
            order.Id,
            order.CustomerId,
            order.Status.ToString(),
            order.TotalAmount.Amount,
            order.TotalAmount.Currency,
            order.Items.Select(i => new ContractOrderItemDto(
                i.Id,
                i.ProductId,
                i.SellerId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice.Amount,
                i.UnitPrice.Currency)).ToList());
    }

    public async Task<Result> MarkPaidAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return Result.Failure("order.not_found", "Order not found.");

        try
        {
            order.MarkPaid();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }

    public async Task<Result> ConfirmAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return Result.Failure("order.not_found", "Order not found.");

        try
        {
            order.Confirm();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }

    public async Task<Result> CancelAsync(Guid orderId, string reason, CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return Result.Failure("order.not_found", "Order not found.");

        try
        {
            order.Cancel(reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
