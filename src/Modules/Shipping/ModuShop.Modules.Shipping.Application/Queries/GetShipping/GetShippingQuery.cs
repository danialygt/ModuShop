using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Shipping.Application.Abstractions;

namespace ModuShop.Modules.Shipping.Application.Queries.GetShipping;

public sealed record GetShippingQuery(Guid Id) : IQuery<ShippingDto>;

public sealed record ShippingDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetShippingQueryHandler : IQueryHandler<GetShippingQuery, ShippingDto>
{
    private readonly IShippingReadStore _readStore;

    public GetShippingQueryHandler(IShippingReadStore readStore) => _readStore = readStore;

    public async Task<Result<ShippingDto>> Handle(GetShippingQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<ShippingDto>("shipping.not_found", "Shipping not found.");
        return Result.Success(dto);
    }
}
