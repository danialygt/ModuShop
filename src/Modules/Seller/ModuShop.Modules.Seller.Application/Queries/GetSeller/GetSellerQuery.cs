using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Seller.Application.Abstractions;

namespace ModuShop.Modules.Seller.Application.Queries.GetSeller;

public sealed record GetSellerQuery(Guid Id) : IQuery<SellerDto>;

public sealed record SellerDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetSellerQueryHandler : IQueryHandler<GetSellerQuery, SellerDto>
{
    private readonly ISellerReadStore _readStore;

    public GetSellerQueryHandler(ISellerReadStore readStore) => _readStore = readStore;

    public async Task<Result<SellerDto>> Handle(GetSellerQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<SellerDto>("seller.not_found", "Seller not found.");
        return Result.Success(dto);
    }
}
