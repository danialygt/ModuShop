using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Identity.Application.Abstractions;

namespace ModuShop.Modules.Identity.Application.Queries.GetIdentity;

public sealed record GetIdentityQuery(Guid Id) : IQuery<IdentityDto>;

public sealed record IdentityDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetIdentityQueryHandler : IQueryHandler<GetIdentityQuery, IdentityDto>
{
    private readonly IIdentityReadStore _readStore;

    public GetIdentityQueryHandler(IIdentityReadStore readStore) => _readStore = readStore;

    public async Task<Result<IdentityDto>> Handle(GetIdentityQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<IdentityDto>("identity.not_found", "Identity not found.");
        return Result.Success(dto);
    }
}
