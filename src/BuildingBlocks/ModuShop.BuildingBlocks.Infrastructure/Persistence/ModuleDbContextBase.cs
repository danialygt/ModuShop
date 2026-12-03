using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Inbox;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;

namespace ModuShop.BuildingBlocks.Infrastructure.Persistence;

public abstract class ModuleDbContextBase : DbContext
{
    private readonly IPublisher? _publisher;

    protected ModuleDbContextBase(DbContextOptions options, IPublisher? publisher = null) : base(options)
    {
        _publisher = publisher;
    }

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    protected abstract string Schema { get; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.ToTable("OutboxMessages", Schema);
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).HasMaxLength(500).IsRequired();
            b.Property(x => x.Content).IsRequired();
            b.HasIndex(x => x.ProcessedOnUtc);
        });

        modelBuilder.Entity<InboxMessage>(b =>
        {
            b.ToTable("InboxMessages", Schema);
            // EventId + Consumer: same event can be consumed by multiple handlers exactly once each.
            b.HasKey(x => new { x.Id, x.Consumer });
            b.Property(x => x.Consumer).HasMaxLength(200).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }

    public async Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var message = new OutboxMessage
        {
            Id = integrationEvent.EventId,
            Type = integrationEvent.EventType,
            Content = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType()),
            OccurredOnUtc = integrationEvent.OccurredOnUtc,
            Version = integrationEvent.Version
        };

        await OutboxMessages.AddAsync(message, cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker.Entries<IHasDomainEvents>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .SelectMany(e =>
            {
                var events = e.DomainEvents.ToList();
                e.ClearDomainEvents();
                return events;
            })
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        if (_publisher is not null)
        {
            foreach (var domainEvent in domainEvents)
                await _publisher.Publish(domainEvent, cancellationToken);
        }

        return result;
    }
}
