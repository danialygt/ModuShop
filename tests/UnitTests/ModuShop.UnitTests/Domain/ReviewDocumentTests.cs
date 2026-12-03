using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Domain.Entities;
using ModuShop.Modules.Review.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class ReviewDocumentTests
{
    [Fact]
    public void Product_review_rejects_invalid_rating()
    {
        var act = () => ProductReview.Submit(Guid.NewGuid(), Guid.NewGuid(), 0, "Bad", "x");
        act.Should().Throw<DomainException>().Which.Code.Should().Be("review.rating_invalid");
    }

    [Fact]
    public void Product_review_can_be_approved()
    {
        var review = ProductReview.Submit(Guid.NewGuid(), Guid.NewGuid(), 5, "Great", "Works well");
        review.Approve();
        review.Status.Should().Be(ReviewModerationStatus.Approved);
    }

    [Fact]
    public void Stored_document_requires_positive_size()
    {
        var act = () => StoredDocument.Register("a.pdf", "application/pdf", "docs/a.pdf", 0, DocumentKind.Invoice);
        act.Should().Throw<DomainException>().Which.Code.Should().Be("document.size_invalid");
    }

    [Fact]
    public void Stored_document_soft_delete_is_idempotent()
    {
        var doc = StoredDocument.Register("a.pdf", "application/pdf", "docs/a.pdf", 120, DocumentKind.Invoice);
        doc.SoftDelete();
        doc.SoftDelete();
        doc.IsDeleted.Should().BeTrue();
    }
}
