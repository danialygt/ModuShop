using System.Text.Json;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Inbox;

namespace ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

public interface IIntegrationEventHandler
{
    string EventType { get; }
    Task HandleAsync(string content, CancellationToken cancellationToken);
}

public sealed class OutboxDispatcher
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IEnumerable<IIntegrationEventHandler> _handlers;
    private readonly ILogger<OutboxDispatcher> _logger;

    public OutboxDispatcher(
        IServiceScopeFactory scopeFactory,
        IEnumerable<IIntegrationEventHandler> handlers,
        ILogger<OutboxDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _handlers = handlers;
        _logger = logger;
    }

    [AutomaticRetry(Attempts = 5)]
    public async Task DispatchPendingAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContexts = scope.ServiceProvider.GetServices<ModuleDbContextAccessor>();

        foreach (var accessor in dbContexts)
        {
            await DispatchForContextAsync(accessor.CreateContext(scope.ServiceProvider), cancellationToken);
        }
    }

    private async Task DispatchForContextAsync(DbContext db, CancellationToken cancellationToken)
    {
        if (db is not ModuleDbContextBase moduleDb)
            return;

        var pending = await moduleDb.OutboxMessages
            .Where(x => x.ProcessedOnUtc == null && x.RetryCount < 10)
            .OrderBy(x => x.OccurredOnUtc)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                var handlers = _handlers.Where(h => h.EventType == message.Type).ToList();
                foreach (var handler in handlers)
                {
                    var consumer = handler.GetType().FullName ?? handler.GetType().Name;
                    var acquired = await InboxGuard.TryAcquireAsync(moduleDb, message.Id, consumer, cancellationToken);
                    if (!acquired)
                    {
                        _logger.LogDebug(
                            "Skipping duplicate delivery of {EventId} for consumer {Consumer}",
                            message.Id,
                            consumer);
                        continue;
                    }

                    await handler.HandleAsync(message.Content, cancellationToken);
                    await InboxGuard.MarkProcessedAsync(moduleDb, message.Id, consumer, cancellationToken);
                }

                message.ProcessedOnUtc = DateTime.UtcNow;
                message.Error = null;
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.Message;
                _logger.LogError(ex, "Failed to dispatch outbox message {MessageId} of type {Type}", message.Id, message.Type);
            }
        }

        await moduleDb.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>
/// Registers a factory so Hangfire can resolve each module DbContext without a global UoW.
/// </summary>
public sealed class ModuleDbContextAccessor
{
    private readonly Func<IServiceProvider, ModuleDbContextBase> _factory;

    public ModuleDbContextAccessor(Func<IServiceProvider, ModuleDbContextBase> factory) => _factory = factory;

    public ModuleDbContextBase CreateContext(IServiceProvider sp) => _factory(sp);
}

public abstract class IntegrationEventHandlerBase<TEvent> : IIntegrationEventHandler
    where TEvent : IIntegrationEvent
{
    public abstract string EventType { get; }

    public async Task HandleAsync(string content, CancellationToken cancellationToken)
    {
        var evt = JsonSerializer.Deserialize<TEvent>(content)
                  ?? throw new InvalidOperationException($"Cannot deserialize {typeof(TEvent).Name}");
        await HandleAsync(evt, cancellationToken);
    }

    protected abstract Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken);
}
