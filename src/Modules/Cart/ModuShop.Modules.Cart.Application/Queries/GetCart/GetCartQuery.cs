using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Cart.Application.Abstractions;

namespace ModuShop.Modules.Cart.Application.Queries.GetCart;

public sealed record GetCartQuery(Guid Id) : IQuery<CartDto>;

public sealed record CartDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetCartQueryHandler : IQueryHandler<GetCartQuery, CartDto>
{
    private readonly ICartReadStore _readStore;

    public GetCartQueryHandler(ICartReadStore readStore) => _readStore = readStore;

    public async Task<Result<CartDto>> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<CartDto>("cart.not_found", "Cart not found.");
        return Result.Success(dto);
    }
}
