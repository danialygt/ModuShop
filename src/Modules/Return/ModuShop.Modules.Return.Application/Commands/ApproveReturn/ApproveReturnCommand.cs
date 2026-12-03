using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Sagas;

namespace ModuShop.Modules.Return.Application.Commands.ApproveReturn;

public sealed record ApproveReturnCommand(Guid ReturnId) : ICommand;

public sealed class ApproveReturnCommandValidator : AbstractValidator<ApproveReturnCommand>
{
    public ApproveReturnCommandValidator() => RuleFor(x => x.ReturnId).NotEmpty();
}

public sealed class ApproveReturnCommandHandler : ICommandHandler<ApproveReturnCommand>
{
    private readonly IReturnRepository _repository;
    private readonly IReturnUnitOfWork _unitOfWork;
    private readonly IReturnProcessManager _processManager;

    public ApproveReturnCommandHandler(IReturnRepository repository, IReturnUnitOfWork unitOfWork, IReturnProcessManager processManager)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _processManager = processManager;
    }

    public async Task<Result> Handle(ApproveReturnCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.ReturnId, cancellationToken);
        if (entity is null)
            return Result.Failure("return.not_found", "Return not found.");

        try
        {
            entity.Approve();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _processManager.OnApprovedAsync(entity.Id, cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
