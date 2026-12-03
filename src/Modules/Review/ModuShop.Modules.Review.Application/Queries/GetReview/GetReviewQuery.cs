using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Review.Application.Abstractions;

namespace ModuShop.Modules.Review.Application.Queries.GetReview;

public sealed record GetReviewQuery(Guid Id) : IQuery<ReviewDto>;

public sealed record ReviewDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetReviewQueryHandler : IQueryHandler<GetReviewQuery, ReviewDto>
{
    private readonly IReviewReadStore _readStore;

    public GetReviewQueryHandler(IReviewReadStore readStore) => _readStore = readStore;

    public async Task<Result<ReviewDto>> Handle(GetReviewQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<ReviewDto>("review.not_found", "Review not found.");
        return Result.Success(dto);
    }
}
