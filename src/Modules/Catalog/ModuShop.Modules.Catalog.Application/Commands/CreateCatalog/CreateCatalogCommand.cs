using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Domain.Entities;

namespace ModuShop.Modules.Catalog.Application.Commands.CreateCatalog;

public sealed record CreateCatalogCommand(string Name) : ICommand<Guid>;

public sealed class CreateCatalogCommandValidator : AbstractValidator<CreateCatalogCommand>
{
    public CreateCatalogCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateCatalogCommandHandler : ICommandHandler<CreateCatalogCommand, Guid>
{
    private readonly ICatalogRepository _repository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public CreateCatalogCommandHandler(ICatalogRepository repository, ICatalogUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCatalogCommand request, CancellationToken cancellationToken)
    {
        var entity = CatalogRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
