using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Pricing.Application.Abstractions;

namespace ModuShop.Modules.Pricing.Application.Queries.GetPricing;

public sealed record GetPricingQuery(Guid Id) : IQuery<PricingDto>;

public sealed record PricingDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetPricingQueryHandler : IQueryHandler<GetPricingQuery, PricingDto>
{
    private readonly IPricingReadStore _readStore;

    public GetPricingQueryHandler(IPricingReadStore readStore) => _readStore = readStore;

    public async Task<Result<PricingDto>> Handle(GetPricingQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<PricingDto>("pricing.not_found", "Pricing not found.");
        return Result.Success(dto);
    }
}
