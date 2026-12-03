using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Application.Abstractions;
using ModuShop.Modules.Document.Domain.Entities;

namespace ModuShop.Modules.Document.Application.Commands.CreateDocument;

public sealed record CreateDocumentCommand(string Name) : ICommand<Guid>;

public sealed class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateDocumentCommandHandler : ICommandHandler<CreateDocumentCommand, Guid>
{
    private readonly IDocumentRepository _repository;
    private readonly IDocumentUnitOfWork _unitOfWork;

    public CreateDocumentCommandHandler(IDocumentRepository repository, IDocumentUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        var entity = DocumentRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
