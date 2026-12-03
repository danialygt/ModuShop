using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Accounting.Application.Abstractions;
using ModuShop.Modules.Accounting.Domain.Entities;

namespace ModuShop.Modules.Accounting.Application.Commands.CreateAccounting;

public sealed record CreateAccountingCommand(string Name) : ICommand<Guid>;

public sealed class CreateAccountingCommandValidator : AbstractValidator<CreateAccountingCommand>
{
    public CreateAccountingCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateAccountingCommandHandler : ICommandHandler<CreateAccountingCommand, Guid>
{
    private readonly IAccountingRepository _repository;
    private readonly IAccountingUnitOfWork _unitOfWork;

    public CreateAccountingCommandHandler(IAccountingRepository repository, IAccountingUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateAccountingCommand request, CancellationToken cancellationToken)
    {
        var entity = AccountingRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
