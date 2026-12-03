using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Seller.Domain.Events;

namespace ModuShop.Modules.Seller.Domain.Entities;

public enum SellerStatus
{
    PendingApproval = 0,
    Approved = 1,
    Suspended = 2,
    Rejected = 3
}

public sealed class SellerStore : AggregateRoot<Guid>
{
    private SellerStore()
    {
    }

    public Guid OwnerUserId { get; private set; }
    public string StoreName { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public SellerStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    public static SellerStore Register(Guid ownerUserId, string storeName)
    {
        if (ownerUserId == Guid.Empty)
            throw new DomainException("seller.owner_required", "Owner user is required.");
        if (string.IsNullOrWhiteSpace(storeName))
            throw new DomainException("seller.name_required", "Store name is required.");

        var name = storeName.Trim();
        var seller = new SellerStore
        {
            Id = Guid.NewGuid(),
            OwnerUserId = ownerUserId,
            StoreName = name,
            Slug = Slugify(name),
            Status = SellerStatus.PendingApproval,
            CreatedAtUtc = DateTime.UtcNow
        };

        seller.RaiseDomainEvent(new SellerRegisteredDomainEvent(seller.Id, ownerUserId, seller.StoreName));
        return seller;
    }

    public void Approve()
    {
        if (Status == SellerStatus.Approved)
            return;
        if (Status is SellerStatus.Suspended or SellerStatus.Rejected)
            throw new DomainException("seller.invalid_approve", $"Cannot approve seller in status {Status}.");

        Status = SellerStatus.Approved;
        ApprovedAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new SellerApprovedDomainEvent(Id, OwnerUserId));
    }

    public void Suspend(string reason)
    {
        if (Status != SellerStatus.Approved)
            throw new DomainException("seller.invalid_suspend", "Only approved sellers can be suspended.");

        Status = SellerStatus.Suspended;
        RaiseDomainEvent(new SellerSuspendedDomainEvent(Id, reason));
    }

    public bool IsOwnedBy(Guid userId) => OwnerUserId == userId;

    private static string Slugify(string name)
        => string.Join('-', name.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
