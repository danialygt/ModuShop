using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Document.Application.Abstractions;
using ModuShop.Modules.Document.Application.Queries.GetDocument;
using ModuShop.Modules.Document.Domain.Entities;
using ModuShop.Modules.Document.Infrastructure.Persistence;

namespace ModuShop.Modules.Document.Infrastructure.Persistence;

public sealed class DocumentRepository : IDocumentRepository
{
    private readonly DocumentDbContext _db;

    public DocumentRepository(DocumentDbContext db) => _db = db;

    public Task<DocumentRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(DocumentRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class DocumentUnitOfWork : IDocumentUnitOfWork
{
    private readonly DocumentDbContext _db;

    public DocumentUnitOfWork(DocumentDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class DocumentReadStore : IDocumentReadStore
{
    private readonly DocumentDbContext _db;

    public DocumentReadStore(DocumentDbContext db) => _db = db;

    public async Task<DocumentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new DocumentDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
