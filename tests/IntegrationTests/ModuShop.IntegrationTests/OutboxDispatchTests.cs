using FluentAssertions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Payment.Infrastructure.Persistence;
using System.Text.Json;

namespace ModuShop.IntegrationTests;

/// <summary>
/// Outbox dispatch/idempotency without Docker — uses SQLite so CI can run this always.
/// </summary>
public sealed class OutboxDispatchTests
{
    [Fact]
    public async Task Dispatcher_marks_message_processed_and_skips_on_second_run()
    {
        var dbName = $"outbox-{Guid.NewGuid():N}.db";
        await using var db = CreatePaymentDb(dbName);

        await db.Database.EnsureCreatedAsync();

        var evt = new PaymentSucceededIntegrationEvent(
            Guid.NewGuid(),
            Guid.NewGuid(),
            12_000,
            "IRR",
            "gw-demo");

        await db.OutboxMessages.AddAsync(new OutboxMessage
        {
            Id = evt.EventId,
            Type = evt.EventType,
            Content = JsonSerializer.Serialize(evt),
            OccurredOnUtc = evt.OccurredOnUtc,
            Version = evt.Version
        });
        await db.SaveChangesAsync();

        var calls = 0;
        var handler = new CountingHandler(() => calls++);

        await DispatchOnceAsync(dbName, handler);
        calls.Should().Be(1);

        var processed = await db.OutboxMessages.AsNoTracking().SingleAsync();
        // Re-load from a fresh context because dispatcher used another instance.
        await using var verify = CreatePaymentDb(dbName);
        processed = await verify.OutboxMessages.SingleAsync();
        processed.ProcessedOnUtc.Should().NotBeNull();

        await DispatchOnceAsync(dbName, handler);
        calls.Should().Be(1, "already-processed outbox rows must not re-invoke handlers");
    }

    [Fact]
    public async Task Dispatcher_increments_retry_count_on_handler_failure()
    {
        var dbName = $"outbox-fail-{Guid.NewGuid():N}.db";
        await using var db = CreatePaymentDb(dbName);
        await db.Database.EnsureCreatedAsync();

        await db.OutboxMessages.AddAsync(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = "payment.succeeded",
            Content = "{}",
            OccurredOnUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var handler = new FailingHandler();
        await DispatchOnceAsync(dbName, handler);

        await using var verify = CreatePaymentDb(dbName);
        var message = await verify.OutboxMessages.SingleAsync();
        message.ProcessedOnUtc.Should().BeNull();
        message.RetryCount.Should().Be(1);
        message.Error.Should().NotBeNullOrWhiteSpace();
    }

    private static PaymentDbContext CreatePaymentDb(string fileName)
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseSqlite($"Data Source={fileName}")
            .Options;
        return new PaymentDbContext(options, new DesignTimePublisher());
    }

    private static async Task DispatchOnceAsync(string dbName, IIntegrationEventHandler handler)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPublisher, DesignTimePublisher>();
        services.AddDbContext<PaymentDbContext>(o => o.UseSqlite($"Data Source={dbName}"));
        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<PaymentDbContext>()));
        services.AddSingleton<IIntegrationEventHandler>(handler);

        await using var provider = services.BuildServiceProvider();
        var dispatcher = new OutboxDispatcher(
            provider.GetRequiredService<IServiceScopeFactory>(),
            provider.GetServices<IIntegrationEventHandler>(),
            NullLogger<OutboxDispatcher>.Instance);

        await dispatcher.DispatchPendingAsync(CancellationToken.None);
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

    private sealed class FailingHandler : IIntegrationEventHandler
    {
        public string EventType => "payment.succeeded";

        public Task HandleAsync(string content, CancellationToken cancellationToken)
            => throw new InvalidOperationException("boom");
    }
}
