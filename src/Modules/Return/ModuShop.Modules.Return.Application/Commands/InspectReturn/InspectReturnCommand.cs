using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Sagas;
using ModuShop.Modules.Return.Domain.Enums;

namespace ModuShop.Modules.Return.Application.Commands.InspectReturn;

public sealed record InspectReturnCommand(Guid ReturnId, bool Passed, string Notes) : ICommand;

public sealed class InspectReturnCommandValidator : AbstractValidator<InspectReturnCommand>
{
    public InspectReturnCommandValidator()
    {
        RuleFor(x => x.ReturnId).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}

public sealed class InspectReturnCommandHandler : ICommandHandler<InspectReturnCommand>
{
    private readonly IReturnRepository _repository;
    private readonly IReturnUnitOfWork _unitOfWork;
    private readonly IReturnProcessManager _processManager;

    public InspectReturnCommandHandler(IReturnRepository repository, IReturnUnitOfWork unitOfWork, IReturnProcessManager processManager)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _processManager = processManager;
    }

    public async Task<Result> Handle(InspectReturnCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.ReturnId, cancellationToken);
        if (entity is null)
            return Result.Failure("return.not_found", "Return not found.");

        try
        {
            if (entity.Status == ReturnStatus.Approved)
                entity.StartInspection();

            entity.CompleteInspection(request.Passed, request.Notes);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _processManager.OnInspectionCompletedAsync(entity.Id, request.Passed, cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
