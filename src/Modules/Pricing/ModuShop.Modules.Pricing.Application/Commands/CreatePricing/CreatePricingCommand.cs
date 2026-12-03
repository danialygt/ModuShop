using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Pricing.Application.Abstractions;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Application.Commands.CreatePricing;

public sealed record CreatePricingCommand(string Name) : ICommand<Guid>;

public sealed class CreatePricingCommandValidator : AbstractValidator<CreatePricingCommand>
{
    public CreatePricingCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreatePricingCommandHandler : ICommandHandler<CreatePricingCommand, Guid>
{
    private readonly IPricingRepository _repository;
    private readonly IPricingUnitOfWork _unitOfWork;

    public CreatePricingCommandHandler(IPricingRepository repository, IPricingUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreatePricingCommand request, CancellationToken cancellationToken)
    {
        var entity = PricingRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
