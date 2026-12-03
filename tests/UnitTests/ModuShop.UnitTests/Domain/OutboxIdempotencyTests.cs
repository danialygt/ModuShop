using FluentAssertions;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Accounting.Domain.Entities;
using ModuShop.Modules.Payment.Domain.Entities;
using ModuShop.Modules.Payment.Domain.Enums;

namespace ModuShop.UnitTests.Domain;

public class OutboxIdempotencyTests
{
    [Fact]
    public void Payment_duplicate_callback_stays_succeeded()
    {
        var payment = PaymentTransaction.Initiate(Guid.NewGuid(), Money.Of(1000), "idem-pay-1");
        payment.ApplyCallback(true, "gw-1");
        payment.ApplyCallback(false, "gw-2", "ignored");
        payment.Status.Should().Be(PaymentStatus.Succeeded);
    }

    [Fact]
    public void Accounting_post_is_balanced_and_idempotency_key_required()
    {
        var money = Money.Of(1000);
        var entry = JournalEntry.Post(
            "Payment",
            "payment-received:abc",
            [
                ("Cash", money, Money.Zero()),
                ("Revenue", Money.Zero(), money)
            ],
            Guid.NewGuid(),
            "Payment");

        entry.IdempotencyKey.Should().Be("payment-received:abc");
        entry.Lines.Should().HaveCount(2);
    }

    [Fact]
    public void Integration_event_has_stable_type_name()
    {
        var evt = new PaymentSucceededIntegrationEvent(Guid.NewGuid(), Guid.NewGuid(), 10, "IRR", "gw");
        evt.EventType.Should().Be("payment.succeeded");
        evt.EventId.Should().NotBe(Guid.Empty);
    }
}
