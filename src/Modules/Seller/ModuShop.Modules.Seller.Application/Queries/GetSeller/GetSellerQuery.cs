using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Seller.Application.Abstractions;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Application.Queries.GetSeller;

public sealed record GetSellerQuery(Guid Id) : IQuery<SellerDto>;

public sealed record SellerDto(Guid Id, Guid OwnerUserId, string StoreName, string Slug, SellerStatus Status, DateTime CreatedAtUtc);

public sealed class GetSellerQueryHandler : IQueryHandler<GetSellerQuery, SellerDto>
{
    private readonly ISellerReadStore _readStore;

    public GetSellerQueryHandler(ISellerReadStore readStore) => _readStore = readStore;

    public async Task<Result<SellerDto>> Handle(GetSellerQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        return dto is null
            ? Result.Failure<SellerDto>("seller.not_found", "Seller not found.")
            : Result.Success(dto);
    }
}
