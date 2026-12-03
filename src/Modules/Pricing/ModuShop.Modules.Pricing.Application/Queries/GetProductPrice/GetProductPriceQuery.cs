
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Pricing.Application.Abstractions;

namespace ModuShop.Modules.Pricing.Application.Queries.GetProductPrice;

public sealed record GetProductPriceQuery(Guid ProductId) : IQuery<ProductPriceDto>;

public sealed record ProductPriceDto(
    Guid Id,
    Guid ProductId,
    decimal Amount,
    string Currency,
    DateTime ValidFromUtc,
    DateTime? ValidToUtc);

public sealed record PriceHistoryDto(
    Guid Id,
    decimal Amount,
    string Currency,
    DateTime ValidFromUtc,
    DateTime? ValidToUtc,
    DateTime RecordedAtUtc);

public sealed class GetProductPriceQueryHandler : IQueryHandler<GetProductPriceQuery, ProductPriceDto>
{
    private readonly IProductPriceRepository _repository;

    public GetProductPriceQueryHandler(IProductPriceRepository repository) => _repository = repository;

    public async Task<Result<ProductPriceDto>> Handle(GetProductPriceQuery request, CancellationToken cancellationToken)
    {
        var price = await _repository.GetCurrentByProductIdAsync(request.ProductId, DateTime.UtcNow, cancellationToken);
        if (price is null)
            return Result.Failure<ProductPriceDto>("pricing.not_found", "Current price not found.");

        return Result.Success(new ProductPriceDto(
            price.Id,
            price.ProductId,
            price.Amount.Amount,
            price.Amount.Currency,
            price.ValidFromUtc,
            price.ValidToUtc));
    }
}
