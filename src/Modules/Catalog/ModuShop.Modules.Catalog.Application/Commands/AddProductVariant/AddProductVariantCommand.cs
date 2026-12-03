
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;

namespace ModuShop.Modules.Catalog.Application.Commands.AddProductVariant;

public sealed record AddProductVariantCommand(Guid ProductId, string Sku, string Name) : ICommand<Guid>;

public sealed class AddProductVariantCommandValidator : AbstractValidator<AddProductVariantCommand>
{
    public AddProductVariantCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class AddProductVariantCommandHandler : ICommandHandler<AddProductVariantCommand, Guid>
{
    private readonly IProductRepository _products;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public AddProductVariantCommandHandler(IProductRepository products, ICatalogUnitOfWork unitOfWork)
    {
        _products = products;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(AddProductVariantCommand request, CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
            return Result.Failure<Guid>("catalog.product_not_found", "Product not found.");

        try
        {
            var variant = product.AddVariant(request.Sku, request.Name);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(variant.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
