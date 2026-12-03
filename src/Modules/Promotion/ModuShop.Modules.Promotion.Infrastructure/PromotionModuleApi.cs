using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Promotion.Infrastructure.Persistence;

namespace ModuShop.Modules.Promotion.Infrastructure;

public sealed class PromotionModuleApi : IPromotionModuleApi
{
    private readonly PromotionDbContext _db;

    public PromotionModuleApi(PromotionDbContext db) => _db = db;

    public async Task<Result<PromotionQuoteDto>> QuoteAsync(
        string code,
        decimal orderTotal,
        string currency,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result.Failure<PromotionQuoteDto>("promotion.code_required", "Promotion code is required.");

        var promo = await _db.Roots.FirstOrDefaultAsync(
            x => x.Code == code.Trim().ToUpperInvariant(),
            cancellationToken);

        if (promo is null)
            return Result.Failure<PromotionQuoteDto>("promotion.not_found", "Promotion code not found.");

        try
        {
            var total = Money.Of(orderTotal, currency);
            var discount = promo.CalculateDiscount(total);
            var payable = total.Subtract(discount);
            return Result.Success(new PromotionQuoteDto(
                promo.Id,
                promo.Code,
                discount.Amount,
                payable.Amount,
                currency));
        }
        catch (DomainException ex)
        {
            return Result.Failure<PromotionQuoteDto>(ex.Code, ex.Message);
        }
    }
}
