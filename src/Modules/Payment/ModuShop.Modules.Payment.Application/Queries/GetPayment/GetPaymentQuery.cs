using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Payment.Application.Abstractions;

namespace ModuShop.Modules.Payment.Application.Queries.GetPayment;

public sealed record GetPaymentQuery(Guid Id) : IQuery<PaymentDto>;

public sealed record PaymentDto(Guid Id, Guid OrderId, string Status, decimal Amount, string Currency, DateTime CreatedAtUtc);

public sealed class GetPaymentQueryHandler : IQueryHandler<GetPaymentQuery, PaymentDto>
{
    private readonly IPaymentReadStore _readStore;

    public GetPaymentQueryHandler(IPaymentReadStore readStore) => _readStore = readStore;

    public async Task<Result<PaymentDto>> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<PaymentDto>("payment.not_found", "Payment not found.");
        return Result.Success(dto);
    }
}
