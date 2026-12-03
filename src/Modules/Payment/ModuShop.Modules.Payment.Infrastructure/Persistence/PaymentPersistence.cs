using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Payment.Application.Abstractions;
using ModuShop.Modules.Payment.Application.Queries.GetPayment;
using ModuShop.Modules.Payment.Domain.Entities;
using ModuShop.Modules.Payment.Infrastructure.Persistence;

namespace ModuShop.Modules.Payment.Infrastructure.Persistence;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _db;

    public PaymentRepository(PaymentDbContext db) => _db = db;

    public Task<PaymentRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(PaymentRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class PaymentUnitOfWork : IPaymentUnitOfWork
{
    private readonly PaymentDbContext _db;

    public PaymentUnitOfWork(PaymentDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class PaymentReadStore : IPaymentReadStore
{
    private readonly PaymentDbContext _db;

    public PaymentReadStore(PaymentDbContext db) => _db = db;

    public async Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new PaymentDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
