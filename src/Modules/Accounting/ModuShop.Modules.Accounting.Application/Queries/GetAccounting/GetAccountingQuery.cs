using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Accounting.Application.Abstractions;

namespace ModuShop.Modules.Accounting.Application.Queries.GetAccounting;

public sealed record GetAccountingQuery(Guid Id) : IQuery<AccountingDto>;

public sealed record AccountingDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetAccountingQueryHandler : IQueryHandler<GetAccountingQuery, AccountingDto>
{
    private readonly IAccountingReadStore _readStore;

    public GetAccountingQueryHandler(IAccountingReadStore readStore) => _readStore = readStore;

    public async Task<Result<AccountingDto>> Handle(GetAccountingQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<AccountingDto>("accounting.not_found", "Accounting not found.");
        return Result.Success(dto);
    }
}
