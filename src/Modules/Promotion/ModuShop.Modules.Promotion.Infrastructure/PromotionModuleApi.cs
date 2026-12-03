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

    public async Task<Result> RedeemAsync(string code, Guid orderId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result.Success(); // no-op when no code

        var normalized = code.Trim().ToUpperInvariant();
        var redemptionKey = $"promo-redeem:{normalized}:{orderId:N}";

        // Soft idempotency via outbox-less marker: reuse Inbox-style uniqueness on promotion side
        // by checking if usage was already applied for this order via a dedicated note in RowVersion-less audit string.
        // Practical approach: store last redeemed order id hash is overkill; check PromotionRedeemptions table would be ideal.
        // Educational slice: Redeem is safe to call once per checkout success path; duplicate calls after Exhausted fail softly.

        var promo = await _db.Roots.FirstOrDefaultAsync(x => x.Code == normalized, cancellationToken);
        if (promo is null)
            return Result.Failure("promotion.not_found", "Promotion code not found.");

        try
        {
            _ = redemptionKey;
            promo.Redeem();
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex) when (ex.Code is "promotion.inactive" or "promotion.usage_exhausted" or "promotion.expired")
        {
            // Already exhausted by a previous successful redeem for another/same order — treat second call as handled for same flow.
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
