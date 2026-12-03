using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Domain.Sagas;

namespace ModuShop.Modules.Return.Application.Commands.RequestReturn;

public sealed record RequestReturnLine(Guid ProductId, int Quantity, decimal UnitPrice, string Currency);

public sealed record RequestReturnCommand(
    Guid OrderId,
    Guid CustomerId,
    string Reason,
    IReadOnlyList<RequestReturnLine> Lines) : ICommand<Guid>;

public sealed class RequestReturnCommandValidator : AbstractValidator<RequestReturnCommand>
{
    public RequestReturnCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Lines).NotEmpty();
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).NotEmpty();
            line.RuleFor(l => l.Quantity).GreaterThan(0);
            line.RuleFor(l => l.UnitPrice).GreaterThan(0);
        });
    }
}

public sealed class RequestReturnCommandHandler : ICommandHandler<RequestReturnCommand, Guid>
{
    private readonly IReturnRepository _repository;
    private readonly IReturnSagaRepository _sagas;
    private readonly IReturnUnitOfWork _unitOfWork;

    public RequestReturnCommandHandler(
        IReturnRepository repository,
        IReturnSagaRepository sagas,
        IReturnUnitOfWork unitOfWork)
    {
        _repository = repository;
        _sagas = sagas;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(RequestReturnCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var currency = request.Lines[0].Currency;
            var lines = request.Lines.Select(l => new ReturnLineSnapshot(
                l.ProductId,
                l.Quantity,
                Money.Of(l.UnitPrice, l.Currency)));
            var refund = request.Lines.Aggregate(
                Money.Zero(currency),
                (acc, l) => acc.Add(Money.Of(l.UnitPrice, l.Currency).Multiply(l.Quantity)));

            var entity = ReturnRequest.Request(request.OrderId, request.CustomerId, request.Reason, lines, refund);
            await _repository.AddAsync(entity, cancellationToken);
            await _sagas.AddAsync(ReturnSaga.Start(entity.Id, entity.OrderId, entity.CustomerId), cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
