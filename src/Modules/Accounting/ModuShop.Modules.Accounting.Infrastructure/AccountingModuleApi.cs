using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Accounting.Domain.Entities;
using ModuShop.Modules.Accounting.Infrastructure.Persistence;

namespace ModuShop.Modules.Accounting.Infrastructure;

public sealed class AccountingModuleApi : IAccountingModuleApi
{
    private readonly AccountingDbContext _db;

    public AccountingModuleApi(AccountingDbContext db) => _db = db;

    public async Task<Result<Guid>> PostPaymentReceivedAsync(
        Guid paymentId,
        Guid orderId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        var existing = await _db.JournalEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);

        if (existing is not null)
            return Result.Success(existing.Id);

        try
        {
            var money = Money.Of(amount, currency);
            var entry = JournalEntry.Post(
                description: $"Payment received for order {orderId:N}",
                idempotencyKey: idempotencyKey,
                lines:
                [
                    ("Cash", money, Money.Zero(currency)),
                    ("Revenue", Money.Zero(currency), money)
                ],
                referenceId: paymentId,
                referenceType: "Payment");

            await _db.JournalEntries.AddAsync(entry, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(entry.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
        catch (DbUpdateException)
        {
            // Concurrent duplicate idempotency key.
            var again = await _db.JournalEntries.AsNoTracking()
                .FirstAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);
            return Result.Success(again.Id);
        }
    }

    public async Task<Result<Guid>> PostRefundAsync(
        Guid returnId,
        Guid orderId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        var existing = await _db.JournalEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);

        if (existing is not null)
            return Result.Success(existing.Id);

        try
        {
            var money = Money.Of(amount, currency);
            var entry = JournalEntry.Post(
                description: $"Refund for return {returnId:N} / order {orderId:N}",
                idempotencyKey: idempotencyKey,
                lines:
                [
                    ("Revenue", money, Money.Zero(currency)),
                    ("Cash", Money.Zero(currency), money)
                ],
                referenceId: returnId,
                referenceType: "Return");

            await _db.JournalEntries.AddAsync(entry, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(entry.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
        catch (DbUpdateException)
        {
            var again = await _db.JournalEntries.AsNoTracking()
                .FirstAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);
            return Result.Success(again.Id);
        }
    }
}
