using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Promotion.Application.Abstractions;
using ModuShop.Modules.Promotion.Domain.Entities;

namespace ModuShop.Modules.Promotion.Application.Commands.CreatePromotion;

public sealed record CreatePromotionCommand(string Name) : ICommand<Guid>;

public sealed class CreatePromotionCommandValidator : AbstractValidator<CreatePromotionCommand>
{
    public CreatePromotionCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreatePromotionCommandHandler : ICommandHandler<CreatePromotionCommand, Guid>
{
    private readonly IPromotionRepository _repository;
    private readonly IPromotionUnitOfWork _unitOfWork;

    public CreatePromotionCommandHandler(IPromotionRepository repository, IPromotionUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreatePromotionCommand request, CancellationToken cancellationToken)
    {
        var entity = PromotionRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
