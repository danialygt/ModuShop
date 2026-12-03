using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Customer.Application.Abstractions;

namespace ModuShop.Modules.Customer.Application.Queries.GetCustomer;

public sealed record GetCustomerQuery(Guid Id) : IQuery<CustomerDto>;

public sealed record CustomerDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetCustomerQueryHandler : IQueryHandler<GetCustomerQuery, CustomerDto>
{
    private readonly ICustomerReadStore _readStore;

    public GetCustomerQueryHandler(ICustomerReadStore readStore) => _readStore = readStore;

    public async Task<Result<CustomerDto>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<CustomerDto>("customer.not_found", "Customer not found.");
        return Result.Success(dto);
    }
}
