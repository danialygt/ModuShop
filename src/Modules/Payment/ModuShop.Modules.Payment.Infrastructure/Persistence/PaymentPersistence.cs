using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.Modules.Payment.Application.Abstractions;
using ModuShop.Modules.Payment.Application.Queries.GetPayment;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Infrastructure.Persistence;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _db;

    public PaymentRepository(PaymentDbContext db) => _db = db;

    public Task<PaymentTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Payments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<PaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
        => _db.Payments.FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task AddAsync(PaymentTransaction aggregate, CancellationToken cancellationToken = default)
        => await _db.Payments.AddAsync(aggregate, cancellationToken);
}

public sealed class PaymentUnitOfWork : IPaymentUnitOfWork
{
    private readonly PaymentDbContext _db;

    public PaymentUnitOfWork(PaymentDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);

    public Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
        => _db.AddIntegrationEventAsync(integrationEvent, cancellationToken);
}

public sealed class PaymentReadStore : IPaymentReadStore
{
    private readonly PaymentDbContext _db;

    public PaymentReadStore(PaymentDbContext db) => _db = db;

    public async Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Payments.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new PaymentDto(x.Id, x.OrderId, x.Status.ToString(), x.Amount.Amount, x.Amount.Currency, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
