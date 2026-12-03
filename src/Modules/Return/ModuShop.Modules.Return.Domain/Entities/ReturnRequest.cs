using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Return.Domain.Enums;
using ModuShop.Modules.Return.Domain.Events;

namespace ModuShop.Modules.Return.Domain.Entities;

public sealed class ReturnRequest : AggregateRoot<Guid>
{
    private readonly List<ReturnLine> _lines = [];

    private ReturnRequest()
    {
        RefundAmount = Money.Zero();
    }

    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public ReturnStatus Status { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public string? RejectionReason { get; private set; }
    public string? InspectionNotes { get; private set; }
    public bool InspectionPassed { get; private set; }
    public Money RefundAmount { get; private set; }
    public Guid? RefundPaymentId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    public IReadOnlyCollection<ReturnLine> Lines => _lines.AsReadOnly();

    public static ReturnRequest Request(
        Guid orderId,
        Guid customerId,
        string reason,
        IEnumerable<ReturnLineSnapshot> lines,
        Money refundAmount)
    {
        if (orderId == Guid.Empty)
            throw new DomainException("return.order_required", "OrderId is required.");
        if (customerId == Guid.Empty)
            throw new DomainException("return.customer_required", "CustomerId is required.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("return.reason_required", "Reason is required.");

        var lineList = lines.ToList();
        if (lineList.Count == 0)
            throw new DomainException("return.empty", "Return must include at least one line.");

        var now = DateTime.UtcNow;
        var entity = new ReturnRequest
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            CustomerId = customerId,
            Status = ReturnStatus.Requested,
            Reason = reason.Trim(),
            RefundAmount = refundAmount,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        foreach (var line in lineList)
            entity._lines.Add(new ReturnLine(line.ProductId, line.Quantity, line.UnitPrice));

        entity.RaiseDomainEvent(new ReturnRequestedDomainEvent(entity.Id, orderId, customerId));
        return entity;
    }

    public void Approve()
    {
        EnsureStatus(ReturnStatus.Requested);
        Transition(ReturnStatus.Approved);
        RaiseDomainEvent(new ReturnApprovedDomainEvent(Id, OrderId, CustomerId, RefundAmount.Amount, RefundAmount.Currency));
    }

    public void Reject(string reason)
    {
        EnsureStatus(ReturnStatus.Requested);
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? "Rejected" : reason.Trim();
        Transition(ReturnStatus.Rejected);
        RaiseDomainEvent(new ReturnRejectedDomainEvent(Id, RejectionReason));
    }

    public void StartInspection()
    {
        EnsureStatus(ReturnStatus.Approved);
        Transition(ReturnStatus.Inspecting);
    }

    public void CompleteInspection(bool passed, string notes)
    {
        EnsureStatus(ReturnStatus.Inspecting);
        InspectionPassed = passed;
        InspectionNotes = notes?.Trim();
        Transition(ReturnStatus.Inspected);
        RaiseDomainEvent(new ReturnInspectedDomainEvent(Id, passed));
    }

    public void InitiateRefund(Guid refundPaymentId)
    {
        EnsureStatus(ReturnStatus.Inspected);
        if (!InspectionPassed)
            throw new DomainException("return.inspection_failed", "Cannot refund a failed inspection.");

        RefundPaymentId = refundPaymentId;
        Transition(ReturnStatus.RefundInitiated);
        RaiseDomainEvent(new ReturnRefundInitiatedDomainEvent(Id, refundPaymentId, RefundAmount.Amount, RefundAmount.Currency));
    }

    public void Complete()
    {
        EnsureStatus(ReturnStatus.RefundInitiated);
        Transition(ReturnStatus.Completed);
    }

    public void MarkCompensated(string reason)
    {
        RejectionReason = reason;
        Transition(ReturnStatus.Compensated);
    }

    private void EnsureStatus(ReturnStatus expected)
    {
        if (Status != expected)
            throw new DomainException("return.invalid_transition", $"Expected {expected} but was {Status}.");
    }

    private void Transition(ReturnStatus next)
    {
        Status = next;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}

public sealed record ReturnLineSnapshot(Guid ProductId, int Quantity, Money UnitPrice);

public sealed class ReturnLine
{
    private ReturnLine()
    {
        UnitPrice = Money.Zero();
    }

    public ReturnLine(Guid productId, int quantity, Money unitPrice)
    {
        if (quantity <= 0)
            throw new DomainException("return.invalid_quantity", "Quantity must be positive.");
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
}
