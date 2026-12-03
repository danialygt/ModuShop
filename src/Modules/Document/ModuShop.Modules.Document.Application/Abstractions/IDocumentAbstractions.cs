using ModuShop.Modules.Document.Application.Queries.GetDocument;
using ModuShop.Modules.Document.Domain.Entities;

namespace ModuShop.Modules.Document.Application.Abstractions;

public interface IDocumentRepository
{
    Task<DocumentRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(DocumentRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IDocumentUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IDocumentReadStore
{
    Task<DocumentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
