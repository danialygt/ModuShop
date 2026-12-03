using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Customer.Application.Abstractions;
using ModuShop.Modules.Customer.Application.Queries.GetCustomer;
using ModuShop.Modules.Customer.Domain.Entities;

namespace ModuShop.Modules.Customer.Infrastructure.Persistence;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly CustomerDbContext _db;

    public CustomerRepository(CustomerDbContext db) => _db = db;

    public Task<CustomerProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Customers.Include(x => x.Addresses).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<CustomerProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => _db.Customers.Include(x => x.Addresses).FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task AddAsync(CustomerProfile aggregate, CancellationToken cancellationToken = default)
        => await _db.Customers.AddAsync(aggregate, cancellationToken);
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
        return await _db.Customers.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CustomerDto(x.Id, x.UserId, x.FullName, x.Email.Value, x.Phone, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
