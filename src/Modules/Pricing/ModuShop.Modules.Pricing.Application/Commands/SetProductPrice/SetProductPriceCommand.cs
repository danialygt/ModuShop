
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Pricing.Application.Abstractions;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Application.Commands.SetProductPrice;

public sealed record SetProductPriceCommand(
    Guid ProductId,
    decimal Amount,
    string Currency,
    DateTime? ValidFromUtc,
    DateTime? ValidToUtc) : ICommand<Guid>;

public sealed class SetProductPriceCommandValidator : AbstractValidator<SetProductPriceCommand>
{
    public SetProductPriceCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
    }
}

public sealed class SetProductPriceCommandHandler : ICommandHandler<SetProductPriceCommand, Guid>
{
    private readonly IProductPriceRepository _repository;
    private readonly IPricingUnitOfWork _unitOfWork;

    public SetProductPriceCommandHandler(IProductPriceRepository repository, IPricingUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(SetProductPriceCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var money = Money.Of(request.Amount, request.Currency);
            var existing = await _repository.GetCurrentByProductIdAsync(request.ProductId, DateTime.UtcNow, cancellationToken);

            if (existing is null)
            {
                var created = ProductPrice.Create(request.ProductId, money, request.ValidFromUtc, request.ValidToUtc);
                await _repository.AddAsync(created, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Result.Success(created.Id);
            }

            existing.ChangePrice(money, request.ValidFromUtc, request.ValidToUtc);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(existing.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
