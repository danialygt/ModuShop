using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Application.Abstractions;

namespace ModuShop.Modules.Document.Application.Queries.GetDocument;

public sealed record GetDocumentQuery(Guid Id) : IQuery<DocumentDto>;

public sealed record DocumentDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetDocumentQueryHandler : IQueryHandler<GetDocumentQuery, DocumentDto>
{
    private readonly IDocumentReadStore _readStore;

    public GetDocumentQueryHandler(IDocumentReadStore readStore) => _readStore = readStore;

    public async Task<Result<DocumentDto>> Handle(GetDocumentQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<DocumentDto>("document.not_found", "Document not found.");
        return Result.Success(dto);
    }
}
