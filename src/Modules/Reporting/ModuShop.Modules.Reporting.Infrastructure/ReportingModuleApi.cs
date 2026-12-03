using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Reporting.Domain.Entities;
using ModuShop.Modules.Reporting.Infrastructure.Persistence;

namespace ModuShop.Modules.Reporting.Infrastructure;

public sealed class ReportingModuleApi : IReportingModuleApi
{
    private readonly ReportingDbContext _db;

    public ReportingModuleApi(ReportingDbContext db) => _db = db;

    public async Task<Result> ApplyPaymentSucceededAsync(
        Guid paymentId,
        Guid orderId,
        decimal amount,
        string currency,
        DateTime occurredAtUtc,
        CancellationToken cancellationToken = default)
    {
        _ = paymentId;
        _ = orderId;

        var day = DateOnly.FromDateTime(occurredAtUtc == default ? DateTime.UtcNow : occurredAtUtc.ToUniversalTime());
        var normalizedCurrency = currency.Trim().ToUpperInvariant();

        var snapshot = await _db.DailySales
            .FirstOrDefaultAsync(x => x.DayUtc == day && x.Currency == normalizedCurrency, cancellationToken);

        try
        {
            if (snapshot is null)
            {
                snapshot = DailySalesSnapshot.Create(day, normalizedCurrency);
                await _db.DailySales.AddAsync(snapshot, cancellationToken);
            }

            snapshot.ApplyPayment(Money.Of(amount, normalizedCurrency));
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }

    public async Task<Result<DailySalesDto?>> GetDailySalesAsync(
        DateOnly dayUtc,
        string currency,
        CancellationToken cancellationToken = default)
    {
        var normalizedCurrency = currency.Trim().ToUpperInvariant();
        var snapshot = await _db.DailySales.AsNoTracking()
            .FirstOrDefaultAsync(x => x.DayUtc == dayUtc && x.Currency == normalizedCurrency, cancellationToken);

        if (snapshot is null)
            return Result.Success<DailySalesDto?>(null);

        return Result.Success<DailySalesDto?>(
            new DailySalesDto(snapshot.DayUtc, snapshot.Currency, snapshot.PaidOrderCount, snapshot.GrossAmount));
    }
}
