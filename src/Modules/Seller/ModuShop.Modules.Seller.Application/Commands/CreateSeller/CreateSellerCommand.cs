using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Seller.Application.Abstractions;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Application.Commands.CreateSeller;

public sealed record CreateSellerCommand(Guid OwnerUserId, string StoreName) : ICommand<Guid>;

public sealed class CreateSellerCommandValidator : AbstractValidator<CreateSellerCommand>
{
    public CreateSellerCommandValidator()
    {
        RuleFor(x => x.OwnerUserId).NotEmpty();
        RuleFor(x => x.StoreName).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateSellerCommandHandler : ICommandHandler<CreateSellerCommand, Guid>
{
    private readonly ISellerRepository _repository;
    private readonly ISellerUnitOfWork _unitOfWork;

    public CreateSellerCommandHandler(ISellerRepository repository, ISellerUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateSellerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = SellerStore.Register(request.OwnerUserId, request.StoreName);
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
