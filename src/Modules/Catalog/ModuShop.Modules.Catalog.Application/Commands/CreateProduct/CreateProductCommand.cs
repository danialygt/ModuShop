
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Domain.Entities;

namespace ModuShop.Modules.Catalog.Application.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    Guid SellerId,
    Guid? CategoryId,
    string? Description) : ICommand<Guid>;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SellerId).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(4000);
    }
}

public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(
        IProductRepository products,
        ICategoryRepository categories,
        ICatalogUnitOfWork unitOfWork)
    {
        _products = products;
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (request.CategoryId is Guid categoryId)
        {
            var category = await _categories.GetByIdAsync(categoryId, cancellationToken);
            if (category is null || !category.IsActive)
                return Result.Failure<Guid>("catalog.category_not_found", "Category not found.");
        }

        try
        {
            var product = Product.Create(request.Name, request.SellerId, request.CategoryId, request.Description);
            await _products.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(product.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
