using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Order.Application.Abstractions;
using ModuShop.Modules.Order.Domain.Entities;
using OrderAggregate = ModuShop.Modules.Order.Domain.Entities.CustomerOrder;
using ModuShop.Modules.Order.Domain.Enums;
using ModuShop.Modules.Order.Domain.Sagas;

namespace ModuShop.Modules.Order.Application.Checkout;

public interface ICheckoutProcessManager
{
    Task<Result<CheckoutStartResult>> StartAsync(Guid cartId, Guid customerId, CancellationToken cancellationToken = default);
    Task<Result> HandlePaymentSucceededAsync(Guid orderId, Guid paymentId, CancellationToken cancellationToken = default);
    Task<Result> HandlePaymentFailedAsync(Guid orderId, string reason, CancellationToken cancellationToken = default);
}

public sealed record CheckoutStartResult(Guid SagaId, Guid OrderId, Guid PaymentId);

/// <summary>
/// Coordinates validate cart -> reserve inventory -> create pending order -> initiate payment,
/// with compensation (release inventory) on payment failure.
/// </summary>
public sealed class CheckoutProcessManager : ICheckoutProcessManager
{
    private readonly ICartModuleApi _cart;
    private readonly IInventoryModuleApi _inventory;
    private readonly IPaymentModuleApi _payment;
    private readonly IOrderRepository _orders;
    private readonly ICheckoutSagaRepository _sagas;
    private readonly IOrderUnitOfWork _unitOfWork;

    public CheckoutProcessManager(
        ICartModuleApi cart,
        IInventoryModuleApi inventory,
        IPaymentModuleApi payment,
        IOrderRepository orders,
        ICheckoutSagaRepository sagas,
        IOrderUnitOfWork unitOfWork)
    {
        _cart = cart;
        _inventory = inventory;
        _payment = payment;
        _orders = orders;
        _sagas = sagas;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CheckoutStartResult>> StartAsync(
        Guid cartId,
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var saga = CheckoutSaga.Start(cartId, customerId);
        await _sagas.AddAsync(saga, cancellationToken);

        var cart = await _cart.GetCartSnapshotAsync(cartId, cancellationToken);
        if (cart is null || cart.Items.Count == 0)
        {
            saga.MarkFailed("Cart is empty or not found.");
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<CheckoutStartResult>("checkout.cart_invalid", "Cart is empty or not found.");
        }

        if (cart.CustomerId != customerId)
        {
            saga.MarkFailed("Cart does not belong to customer.");
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<CheckoutStartResult>("checkout.cart_owner_mismatch", "Cart does not belong to customer.");
        }

        saga.MarkCartValidated(cart.TotalAmount, cart.Currency);

        var reserved = new List<Guid>();
        foreach (var item in cart.Items)
        {
            var reservationId = Guid.NewGuid();
            var reserve = await _inventory.ReserveAsync(
                item.ProductId,
                item.Quantity,
                reservationId,
                orderId: null,
                cancellationToken);

            if (reserve.IsFailure)
            {
                await CompensateReservationsAsync(reserved, cancellationToken);
                saga.BeginCompensation(reserve.ErrorMessage ?? "Inventory reservation failed.");
                saga.MarkCompensated();
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Result.Failure<CheckoutStartResult>(reserve.ErrorCode!, reserve.ErrorMessage!);
            }

            reserved.Add(reserve.Value);
            saga.AddReservation(item.ProductId, reserve.Value, item.Quantity);
        }

        var lines = cart.Items.Select(i => new OrderLineSnapshot(
            i.ProductId,
            i.SellerId,
            i.ProductName,
            i.Quantity,
            Money.Of(i.UnitPrice, i.Currency)));

        var order = CustomerOrder.Place(customerId, cartId, lines);
        await _orders.AddAsync(order, cancellationToken);
        saga.MarkOrderCreated(order.Id);

        var payment = await _payment.InitiateAsync(
            order.Id,
            order.TotalAmount.Amount,
            order.TotalAmount.Currency,
            idempotencyKey: $"checkout:{saga.Id:N}",
            cancellationToken);

        if (payment.IsFailure)
        {
            order.Cancel(payment.ErrorMessage ?? "Payment initiation failed.");
            await CompensateReservationsAsync(reserved, cancellationToken);
            saga.BeginCompensation(payment.ErrorMessage ?? "Payment initiation failed.");
            saga.MarkCompensated();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<CheckoutStartResult>(payment.ErrorCode!, payment.ErrorMessage!);
        }

        saga.MarkPaymentInitiated(payment.Value);
        await _cart.ClearCartAsync(cartId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new CheckoutStartResult(saga.Id, order.Id, payment.Value));
    }

    public async Task<Result> HandlePaymentSucceededAsync(
        Guid orderId,
        Guid paymentId,
        CancellationToken cancellationToken = default)
    {
        var saga = await _sagas.GetByOrderIdAsync(orderId, cancellationToken);
        if (saga is null)
            return Result.Failure("checkout.saga_not_found", "Checkout saga not found for order.");

        if (saga.State == CheckoutSagaState.Completed)
            return Result.Success();

        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return Result.Failure("order.not_found", "Order not found.");

        order.Confirm();

        foreach (var reservation in saga.Reservations)
        {
            var commit = await _inventory.CommitAsync(reservation.ReservationId, cancellationToken);
            if (commit.IsFailure)
                return commit;
        }

        saga.MarkCompleted();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> HandlePaymentFailedAsync(
        Guid orderId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var saga = await _sagas.GetByOrderIdAsync(orderId, cancellationToken);
        if (saga is null)
            return Result.Failure("checkout.saga_not_found", "Checkout saga not found for order.");

        if (saga.State is CheckoutSagaState.Compensated or CheckoutSagaState.Failed)
            return Result.Success();

        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        if (order is not null && order.Status == OrderStatus.PendingPayment)
            order.Cancel(reason);

        saga.BeginCompensation(reason);
        await CompensateReservationsAsync(saga.Reservations.Select(r => r.ReservationId).ToList(), cancellationToken);
        saga.MarkCompensated();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task CompensateReservationsAsync(IReadOnlyList<Guid> reservationIds, CancellationToken cancellationToken)
    {
        foreach (var reservationId in reservationIds)
            await _inventory.ReleaseAsync(reservationId, cancellationToken);
    }
}
