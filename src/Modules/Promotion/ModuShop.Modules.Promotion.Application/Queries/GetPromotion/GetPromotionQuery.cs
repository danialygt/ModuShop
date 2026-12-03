using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Promotion.Application.Abstractions;

namespace ModuShop.Modules.Promotion.Application.Queries.GetPromotion;

public sealed record GetPromotionQuery(Guid Id) : IQuery<PromotionDto>;

public sealed record PromotionDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetPromotionQueryHandler : IQueryHandler<GetPromotionQuery, PromotionDto>
{
    private readonly IPromotionReadStore _readStore;

    public GetPromotionQueryHandler(IPromotionReadStore readStore) => _readStore = readStore;

    public async Task<Result<PromotionDto>> Handle(GetPromotionQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<PromotionDto>("promotion.not_found", "Promotion not found.");
        return Result.Success(dto);
    }
}
