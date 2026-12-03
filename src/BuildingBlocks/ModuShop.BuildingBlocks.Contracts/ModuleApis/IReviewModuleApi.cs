using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IReviewModuleApi : IModuleApi
{
    Task<Result<Guid>> SubmitAsync(
        Guid productId,
        Guid customerId,
        int rating,
        string title,
        string body,
        Guid? orderId = null,
        CancellationToken cancellationToken = default);

    Task<Result> ApproveAsync(Guid reviewId, CancellationToken cancellationToken = default);
}
