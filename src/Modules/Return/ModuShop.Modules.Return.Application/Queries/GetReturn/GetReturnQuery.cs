using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;

namespace ModuShop.Modules.Return.Application.Queries.GetReturn;

public sealed record GetReturnQuery(Guid Id) : IQuery<ReturnDto>;

public sealed record ReturnLineDto(Guid ProductId, int Quantity, decimal UnitPrice, string Currency);

public sealed record ReturnDto(
    Guid Id,
    Guid OrderId,
    Guid CustomerId,
    string Status,
    string Reason,
    decimal RefundAmount,
    string Currency,
    DateTime CreatedAtUtc,
    IReadOnlyList<ReturnLineDto> Lines);

public sealed class GetReturnQueryHandler : IQueryHandler<GetReturnQuery, ReturnDto>
{
    private readonly IReturnReadStore _readStore;

    public GetReturnQueryHandler(IReturnReadStore readStore) => _readStore = readStore;

    public async Task<Result<ReturnDto>> Handle(GetReturnQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<ReturnDto>("return.not_found", "Return not found.");
        return Result.Success(dto);
    }
}
