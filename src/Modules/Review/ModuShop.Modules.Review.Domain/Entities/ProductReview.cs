using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Review.Domain.Events;

namespace ModuShop.Modules.Review.Domain.Entities;

public enum ReviewModerationStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

/// <summary>
/// Product review written by a customer after purchase. Moderation is required before public listing.
/// </summary>
public sealed class ProductReview : AggregateRoot<Guid>
{
    private ProductReview()
    {
    }

    public Guid ProductId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid? OrderId { get; private set; }
    public int Rating { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public ReviewModerationStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static ProductReview Submit(
        Guid productId,
        Guid customerId,
        int rating,
        string title,
        string body,
        Guid? orderId = null)
    {
        if (productId == Guid.Empty || customerId == Guid.Empty)
            throw new DomainException("review.ids_required", "ProductId and CustomerId are required.");

        if (rating is < 1 or > 5)
            throw new DomainException("review.rating_invalid", "Rating must be between 1 and 5.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("review.title_required", "Title is required.");

        var review = new ProductReview
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            CustomerId = customerId,
            OrderId = orderId,
            Rating = rating,
            Title = title.Trim(),
            Body = (body ?? string.Empty).Trim(),
            Status = ReviewModerationStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };
        review.RaiseDomainEvent(new ReviewSubmittedDomainEvent(review.Id, productId, rating));
        return review;
    }

    public void Approve()
    {
        if (Status == ReviewModerationStatus.Approved)
            return;
        if (Status == ReviewModerationStatus.Rejected)
            throw new DomainException("review.already_rejected", "Rejected reviews cannot be approved.");

        Status = ReviewModerationStatus.Approved;
        RaiseDomainEvent(new ReviewApprovedDomainEvent(Id, ProductId));
    }

    public void Reject(string reason)
    {
        if (Status == ReviewModerationStatus.Rejected)
            return;
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("review.reject_reason_required", "Reject reason is required.");

        Status = ReviewModerationStatus.Rejected;
        RaiseDomainEvent(new ReviewRejectedDomainEvent(Id, reason.Trim()));
    }
}
