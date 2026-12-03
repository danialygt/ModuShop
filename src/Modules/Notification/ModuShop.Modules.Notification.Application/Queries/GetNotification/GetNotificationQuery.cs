using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Notification.Application.Abstractions;

namespace ModuShop.Modules.Notification.Application.Queries.GetNotification;

public sealed record GetNotificationQuery(Guid Id) : IQuery<NotificationDto>;

public sealed record NotificationDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetNotificationQueryHandler : IQueryHandler<GetNotificationQuery, NotificationDto>
{
    private readonly INotificationReadStore _readStore;

    public GetNotificationQueryHandler(INotificationReadStore readStore) => _readStore = readStore;

    public async Task<Result<NotificationDto>> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<NotificationDto>("notification.not_found", "Notification not found.");
        return Result.Success(dto);
    }
}
