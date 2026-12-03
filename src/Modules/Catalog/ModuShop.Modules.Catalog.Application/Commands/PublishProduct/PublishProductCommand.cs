
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;

namespace ModuShop.Modules.Catalog.Application.Commands.PublishProduct;

public sealed record PublishProductCommand(Guid ProductId) : ICommand;

public sealed class PublishProductCommandValidator : AbstractValidator<PublishProductCommand>
{
    public PublishProductCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
    }
}

public sealed class PublishProductCommandHandler : ICommandHandler<PublishProductCommand>
{
    private readonly IProductRepository _products;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public PublishProductCommandHandler(IProductRepository products, ICatalogUnitOfWork unitOfWork)
    {
        _products = products;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(PublishProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
            return Result.Failure("catalog.product_not_found", "Product not found.");

        try
        {
            product.Publish();
            await _unitOfWork.AddIntegrationEventAsync(
                new ProductPublishedIntegrationEvent(product.Id, product.SellerId, product.Name),
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
