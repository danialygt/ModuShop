using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Accounting.Infrastructure;
using ModuShop.Modules.Accounting.Infrastructure.Persistence;

namespace ModuShop.IntegrationTests;

public sealed class AccountingIdempotencyTests
{
    [Fact]
    public async Task PostPaymentReceived_is_idempotent_by_key()
    {
        var dbName = $"acct-{Guid.NewGuid():N}.db";
        await using var db = CreateDb(dbName);
        await db.Database.EnsureCreatedAsync();

        var api = new AccountingModuleApi(db);
        var paymentId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        const string key = "payment-received:demo";

        var first = await api.PostPaymentReceivedAsync(paymentId, orderId, 1000, "IRR", key);
        var second = await api.PostPaymentReceivedAsync(paymentId, orderId, 1000, "IRR", key);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        second.Value.Should().Be(first.Value);

        (await db.JournalEntries.CountAsync()).Should().Be(1);
    }

    private static AccountingDbContext CreateDb(string fileName)
    {
        var options = new DbContextOptionsBuilder<AccountingDbContext>()
            .UseSqlite($"Data Source={fileName}")
            .Options;
        return new AccountingDbContext(options, new DesignTimePublisher());
    }
}
