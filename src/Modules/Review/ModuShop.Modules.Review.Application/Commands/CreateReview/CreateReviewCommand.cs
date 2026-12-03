using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Review.Application.Abstractions;
using ModuShop.Modules.Review.Domain.Entities;

namespace ModuShop.Modules.Review.Application.Commands.CreateReview;

public sealed record CreateReviewCommand(string Name) : ICommand<Guid>;

public sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateReviewCommandHandler : ICommandHandler<CreateReviewCommand, Guid>
{
    private readonly IReviewRepository _repository;
    private readonly IReviewUnitOfWork _unitOfWork;

    public CreateReviewCommandHandler(IReviewRepository repository, IReviewUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var entity = ReviewRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
