using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Domain.Entities;

namespace ModuShop.Modules.Return.Application.Commands.CreateReturn;

public sealed record CreateReturnCommand(string Name) : ICommand<Guid>;

public sealed class CreateReturnCommandValidator : AbstractValidator<CreateReturnCommand>
{
    public CreateReturnCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateReturnCommandHandler : ICommandHandler<CreateReturnCommand, Guid>
{
    private readonly IReturnRepository _repository;
    private readonly IReturnUnitOfWork _unitOfWork;

    public CreateReturnCommandHandler(IReturnRepository repository, IReturnUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateReturnCommand request, CancellationToken cancellationToken)
    {
        var entity = ReturnRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
