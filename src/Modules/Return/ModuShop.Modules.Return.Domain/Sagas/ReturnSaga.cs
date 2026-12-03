using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Return.Domain.Sagas;

public enum ReturnSagaState
{
    Started = 0,
    Approved = 1,
    Inspected = 2,
    RefundInitiated = 3,
    Completed = 4,
    Compensating = 5,
    Compensated = 6,
    Failed = 7
}

/// <summary>
/// Compensation-oriented saga state for the return/refund workflow.
/// </summary>
public sealed class ReturnSaga
{
    private ReturnSaga()
    {
    }

    public Guid Id { get; private set; }
    public Guid ReturnId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public ReturnSagaState State { get; private set; }
    public Guid? RefundPaymentId { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static ReturnSaga Start(Guid returnId, Guid orderId, Guid customerId)
    {
        var now = DateTime.UtcNow;
        return new ReturnSaga
        {
            Id = Guid.NewGuid(),
            ReturnId = returnId,
            OrderId = orderId,
            CustomerId = customerId,
            State = ReturnSagaState.Started,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void MarkApproved() => Transition(ReturnSagaState.Approved);
    public void MarkInspected() => Transition(ReturnSagaState.Inspected);

    public void MarkRefundInitiated(Guid refundPaymentId)
    {
        RefundPaymentId = refundPaymentId;
        Transition(ReturnSagaState.RefundInitiated);
    }

    public void MarkCompleted() => Transition(ReturnSagaState.Completed);

    public void BeginCompensation(string reason)
    {
        FailureReason = reason;
        Transition(ReturnSagaState.Compensating);
    }

    public void MarkCompensated() => Transition(ReturnSagaState.Compensated);

    public void MarkFailed(string reason)
    {
        FailureReason = reason;
        Transition(ReturnSagaState.Failed);
    }

    private void Transition(ReturnSagaState next)
    {
        State = next;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
