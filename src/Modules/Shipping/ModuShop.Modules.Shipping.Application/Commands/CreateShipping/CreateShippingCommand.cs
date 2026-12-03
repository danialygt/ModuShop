using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Shipping.Application.Abstractions;
using ModuShop.Modules.Shipping.Domain.Entities;

namespace ModuShop.Modules.Shipping.Application.Commands.CreateShipping;

public sealed record CreateShippingCommand(string Name) : ICommand<Guid>;

public sealed class CreateShippingCommandValidator : AbstractValidator<CreateShippingCommand>
{
    public CreateShippingCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateShippingCommandHandler : ICommandHandler<CreateShippingCommand, Guid>
{
    private readonly IShippingRepository _repository;
    private readonly IShippingUnitOfWork _unitOfWork;

    public CreateShippingCommandHandler(IShippingRepository repository, IShippingUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateShippingCommand request, CancellationToken cancellationToken)
    {
        var entity = ShippingRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
