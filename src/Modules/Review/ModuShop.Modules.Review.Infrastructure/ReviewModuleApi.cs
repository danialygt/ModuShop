using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Review.Domain.Entities;
using ModuShop.Modules.Review.Infrastructure.Persistence;

namespace ModuShop.Modules.Review.Infrastructure;

public sealed class ReviewModuleApi : IReviewModuleApi
{
    private readonly ReviewDbContext _db;
    private readonly IOrderModuleApi _orders;

    public ReviewModuleApi(ReviewDbContext db, IOrderModuleApi orders)
    {
        _db = db;
        _orders = orders;
    }

    public async Task<Result<Guid>> SubmitAsync(
        Guid productId,
        Guid customerId,
        int rating,
        string title,
        string body,
        Guid? orderId = null,
        CancellationToken cancellationToken = default)
    {
        var purchased = await _orders.CustomerPurchasedProductAsync(customerId, productId, cancellationToken);
        if (!purchased)
            return Result.Failure<Guid>("review.not_verified_purchase", "Customer must purchase the product before reviewing.");

        try
        {
            var review = ProductReview.Submit(productId, customerId, rating, title, body, orderId);
            await _db.Reviews.AddAsync(review, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(review.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }

    public async Task<Result> ApproveAsync(Guid reviewId, CancellationToken cancellationToken = default)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == reviewId, cancellationToken);
        if (review is null)
            return Result.Failure("review.not_found", "Review was not found.");

        try
        {
            review.Approve();
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
