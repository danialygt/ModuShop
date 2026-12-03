using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Domain.Sagas;

namespace ModuShop.Modules.Return.Application.Sagas;

public interface IReturnProcessManager
{
    Task OnApprovedAsync(Guid returnId, CancellationToken cancellationToken = default);
    Task OnInspectionCompletedAsync(Guid returnId, bool passed, CancellationToken cancellationToken = default);
    Task OnRefundInitiatedAsync(Guid returnId, Guid refundPaymentId, CancellationToken cancellationToken = default);
    Task CompensateAsync(Guid returnId, string reason, CancellationToken cancellationToken = default);
}

/// <summary>
/// Compensation-oriented process manager for returns:
/// approve -> inspect -> initiate refund; on failure mark compensated.
/// </summary>
public sealed class ReturnProcessManager : IReturnProcessManager
{
    private readonly IReturnRepository _returns;
    private readonly IReturnSagaRepository _sagas;
    private readonly IReturnUnitOfWork _unitOfWork;
    public ReturnProcessManager(
        IReturnRepository returns,
        IReturnSagaRepository sagas,
        IReturnUnitOfWork unitOfWork)
    {
        _returns = returns;
        _sagas = sagas;
        _unitOfWork = unitOfWork;
    }

    public async Task OnApprovedAsync(Guid returnId, CancellationToken cancellationToken = default)
    {
        var saga = await EnsureSagaAsync(returnId, cancellationToken);
        saga.MarkApproved();
        await _unitOfWork.AddIntegrationEventAsync(
            new ReturnApprovedIntegrationEvent(
                returnId,
                saga.OrderId,
                saga.CustomerId,
                (await _returns.GetByIdAsync(returnId, cancellationToken))!.RefundAmount.Amount,
                (await _returns.GetByIdAsync(returnId, cancellationToken))!.RefundAmount.Currency),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task OnInspectionCompletedAsync(Guid returnId, bool passed, CancellationToken cancellationToken = default)
    {
        var saga = await EnsureSagaAsync(returnId, cancellationToken);
        if (!passed)
        {
            await CompensateAsync(returnId, "Inspection failed", cancellationToken);
            return;
        }

        saga.MarkInspected();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task OnRefundInitiatedAsync(Guid returnId, Guid refundPaymentId, CancellationToken cancellationToken = default)
    {
        var saga = await EnsureSagaAsync(returnId, cancellationToken);
        saga.MarkRefundInitiated(refundPaymentId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CompensateAsync(Guid returnId, string reason, CancellationToken cancellationToken = default)
    {
        var ret = await _returns.GetByIdAsync(returnId, cancellationToken);
        var saga = await EnsureSagaAsync(returnId, cancellationToken);
        if (ret is null)
        {
            saga.MarkFailed(reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        saga.BeginCompensation(reason);
        ret.MarkCompensated(reason);
        saga.MarkCompensated();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<ReturnSaga> EnsureSagaAsync(Guid returnId, CancellationToken cancellationToken)
    {
        var existing = await _sagas.GetByReturnIdAsync(returnId, cancellationToken);
        if (existing is not null)
            return existing;

        var ret = await _returns.GetByIdAsync(returnId, cancellationToken)
                  ?? throw new InvalidOperationException("Return not found for saga.");
        var saga = ReturnSaga.Start(ret.Id, ret.OrderId, ret.CustomerId);
        await _sagas.AddAsync(saga, cancellationToken);
        return saga;
    }
}
