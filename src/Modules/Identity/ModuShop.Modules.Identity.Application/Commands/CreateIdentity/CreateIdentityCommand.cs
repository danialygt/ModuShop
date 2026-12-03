using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Identity.Application.Abstractions;
using ModuShop.Modules.Identity.Domain.Entities;

namespace ModuShop.Modules.Identity.Application.Commands.CreateIdentity;

public sealed record CreateIdentityCommand(string Name) : ICommand<Guid>;

public sealed class CreateIdentityCommandValidator : AbstractValidator<CreateIdentityCommand>
{
    public CreateIdentityCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateIdentityCommandHandler : ICommandHandler<CreateIdentityCommand, Guid>
{
    private readonly IIdentityRepository _repository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public CreateIdentityCommandHandler(IIdentityRepository repository, IIdentityUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateIdentityCommand request, CancellationToken cancellationToken)
    {
        var entity = IdentityRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
