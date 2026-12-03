using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Customer.Application.Abstractions;
using ModuShop.Modules.Customer.Application.Queries.GetCustomer;
using ModuShop.Modules.Customer.Domain.Entities;
using ModuShop.Modules.Customer.Infrastructure.Persistence;

namespace ModuShop.Modules.Customer.Infrastructure.Persistence;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly CustomerDbContext _db;

    public CustomerRepository(CustomerDbContext db) => _db = db;

    public Task<CustomerRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(CustomerRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class CustomerUnitOfWork : ICustomerUnitOfWork
{
    private readonly CustomerDbContext _db;

    public CustomerUnitOfWork(CustomerDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class CustomerReadStore : ICustomerReadStore
{
    private readonly CustomerDbContext _db;

    public CustomerReadStore(CustomerDbContext db) => _db = db;

    public async Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CustomerDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
