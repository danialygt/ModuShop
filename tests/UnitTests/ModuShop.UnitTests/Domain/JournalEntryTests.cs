using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Accounting.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class JournalEntryTests
{
    [Fact]
    public void Post_Requires_Balanced_Debit_And_Credit()
    {
        var act = () => JournalEntry.Post(
            "Unbalanced",
            "key-1",
            [
                ("Cash", Money.Of(100), Money.Zero()),
                ("Revenue", Money.Zero(), Money.Of(90))
            ]);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("accounting.unbalanced");
    }

    [Fact]
    public void Post_Balanced_Entry_Succeeds()
    {
        var entry = JournalEntry.Post(
            "Sale",
            "payment-123",
            [
                ("Cash", Money.Of(100), Money.Zero()),
                ("Revenue", Money.Zero(), Money.Of(100))
            ],
            Guid.NewGuid(),
            "Payment");

        entry.Lines.Should().HaveCount(2);
        entry.IdempotencyKey.Should().Be("payment-123");
    }
}
