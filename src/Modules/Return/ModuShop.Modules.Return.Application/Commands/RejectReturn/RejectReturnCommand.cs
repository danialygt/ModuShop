using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Sagas;

namespace ModuShop.Modules.Return.Application.Commands.RejectReturn;

public sealed record RejectReturnCommand(Guid ReturnId, string Reason) : ICommand;

public sealed class RejectReturnCommandValidator : AbstractValidator<RejectReturnCommand>
{
    public RejectReturnCommandValidator()
    {
        RuleFor(x => x.ReturnId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}

public sealed class RejectReturnCommandHandler : ICommandHandler<RejectReturnCommand>
{
    private readonly IReturnRepository _repository;
    private readonly IReturnUnitOfWork _unitOfWork;
    private readonly IReturnProcessManager _processManager;

    public RejectReturnCommandHandler(IReturnRepository repository, IReturnUnitOfWork unitOfWork, IReturnProcessManager processManager)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _processManager = processManager;
    }

    public async Task<Result> Handle(RejectReturnCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.ReturnId, cancellationToken);
        if (entity is null)
            return Result.Failure("return.not_found", "Return not found.");

        try
        {
            entity.Reject(request.Reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _processManager.CompensateAsync(entity.Id, request.Reason, cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
