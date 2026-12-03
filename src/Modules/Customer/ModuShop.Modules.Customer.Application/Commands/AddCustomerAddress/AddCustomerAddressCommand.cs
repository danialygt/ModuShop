using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Customer.Application.Abstractions;

namespace ModuShop.Modules.Customer.Application.Commands.AddCustomerAddress;

public sealed record AddCustomerAddressCommand(
    Guid CustomerId,
    string Title,
    string Line1,
    string City,
    string PostalCode,
    bool MakeDefault = false) : ICommand<Guid>;

public sealed class AddCustomerAddressCommandValidator : AbstractValidator<AddCustomerAddressCommand>
{
    public AddCustomerAddressCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Line1).NotEmpty().MaximumLength(300);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
    }
}

public sealed class AddCustomerAddressCommandHandler : ICommandHandler<AddCustomerAddressCommand, Guid>
{
    private readonly ICustomerRepository _repository;
    private readonly ICustomerUnitOfWork _unitOfWork;

    public AddCustomerAddressCommandHandler(ICustomerRepository repository, ICustomerUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(AddCustomerAddressCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
            return Result.Failure<Guid>("customer.not_found", "Customer profile not found.");

        try
        {
            var address = customer.AddAddress(
                request.Title,
                request.Line1,
                request.City,
                request.PostalCode,
                request.MakeDefault);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(address.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
