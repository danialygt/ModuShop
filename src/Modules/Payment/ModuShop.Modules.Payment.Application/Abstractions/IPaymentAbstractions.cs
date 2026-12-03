using ModuShop.Modules.Payment.Application.Queries.GetPayment;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Application.Abstractions;

public interface IPaymentRepository
{
    Task<PaymentRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PaymentRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IPaymentUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IPaymentReadStore
{
    Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
