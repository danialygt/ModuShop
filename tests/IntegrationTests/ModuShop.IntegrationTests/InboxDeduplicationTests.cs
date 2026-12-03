using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Payment.Infrastructure.Persistence;
using System.Text.Json;

namespace ModuShop.IntegrationTests;

public sealed class InboxDeduplicationTests
{
    [Fact]
    public async Task Same_outbox_message_does_not_invoke_handler_twice_after_reprocess()
    {
        var dbName = $"inbox-{Guid.NewGuid():N}.db";
        await using var db = CreateDb(dbName);
        await db.Database.EnsureCreatedAsync();

        var evt = new PaymentSucceededIntegrationEvent(Guid.NewGuid(), Guid.NewGuid(), 100, "IRR", "gw");
        await db.OutboxMessages.AddAsync(new OutboxMessage
        {
            Id = evt.EventId,
            Type = evt.EventType,
            Content = JsonSerializer.Serialize(evt),
            OccurredOnUtc = evt.OccurredOnUtc
        });
        await db.SaveChangesAsync();

        var calls = 0;
        var handler = new CountingHandler(() => Interlocked.Increment(ref calls));

        await DispatchAsync(dbName, handler);
        // Simulate crash before outbox ProcessedOnUtc: clear processed flag and re-dispatch.
        await using (var reset = CreateDb(dbName))
        {
            var msg = await reset.OutboxMessages.SingleAsync();
            msg.ProcessedOnUtc = null;
            await reset.SaveChangesAsync();
        }

        await DispatchAsync(dbName, handler);
        calls.Should().Be(1);

        await using var verify = CreateDb(dbName);
        (await verify.InboxMessages.CountAsync()).Should().Be(1);
    }

    private static PaymentDbContext CreateDb(string fileName)
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseSqlite($"Data Source={fileName}")
            .Options;
        return new PaymentDbContext(options, new DesignTimePublisher());
    }

    private static async Task DispatchAsync(string dbName, IIntegrationEventHandler handler)
    {
        var services = new ServiceCollection();
        services.AddSingleton<MediatR.IPublisher, DesignTimePublisher>();
        services.AddDbContext<PaymentDbContext>(o => o.UseSqlite($"Data Source={dbName}"));
        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<PaymentDbContext>()));
        services.AddSingleton<IIntegrationEventHandler>(handler);

        await using var provider = services.BuildServiceProvider();
        var dispatcher = new OutboxDispatcher(
            provider.GetRequiredService<IServiceScopeFactory>(),
            provider.GetServices<IIntegrationEventHandler>(),
            NullLogger<OutboxDispatcher>.Instance);
        await dispatcher.DispatchPendingAsync();
    }

    private sealed class CountingHandler : IntegrationEventHandlerBase<PaymentSucceededIntegrationEvent>
    {
        private readonly Action _onHandle;
        public CountingHandler(Action onHandle) => _onHandle = onHandle;
        public override string EventType => "payment.succeeded";
        protected override Task HandleAsync(PaymentSucceededIntegrationEvent integrationEvent, CancellationToken cancellationToken)
        {
            _onHandle();
            return Task.CompletedTask;
        }
    }
}
