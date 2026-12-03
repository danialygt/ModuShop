using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Reporting.Application.Abstractions;
using ModuShop.Modules.Reporting.Domain.Entities;

namespace ModuShop.Modules.Reporting.Application.Commands.CreateReporting;

public sealed record CreateReportingCommand(string Name) : ICommand<Guid>;

public sealed class CreateReportingCommandValidator : AbstractValidator<CreateReportingCommand>
{
    public CreateReportingCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateReportingCommandHandler : ICommandHandler<CreateReportingCommand, Guid>
{
    private readonly IReportingRepository _repository;
    private readonly IReportingUnitOfWork _unitOfWork;

    public CreateReportingCommandHandler(IReportingRepository repository, IReportingUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateReportingCommand request, CancellationToken cancellationToken)
    {
        var entity = ReportingRoot.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
