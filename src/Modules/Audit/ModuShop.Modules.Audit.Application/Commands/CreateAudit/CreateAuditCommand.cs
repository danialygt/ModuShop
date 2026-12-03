using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Audit.Application.Abstractions;
using ModuShop.Modules.Audit.Domain.Entities;

namespace ModuShop.Modules.Audit.Application.Commands.CreateAudit;

public sealed record CreateAuditCommand(string Name) : ICommand<Guid>;

public sealed class CreateAuditCommandValidator : AbstractValidator<CreateAuditCommand>
{
    public CreateAuditCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateAuditCommandHandler : ICommandHandler<CreateAuditCommand, Guid>
{
    private readonly IAuditRepository _repository;
    private readonly IAuditUnitOfWork _unitOfWork;

    public CreateAuditCommandHandler(IAuditRepository repository, IAuditUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateAuditCommand request, CancellationToken cancellationToken)
    {
        var entity = AuditRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
