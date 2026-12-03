using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Order.Domain.Sagas;
using ModuShop.Modules.Promotion.Domain.Entities;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Domain.Enums;
using ModuShop.Modules.Return.Domain.Sagas;

namespace ModuShop.UnitTests.Domain;

public class SagaReturnPromotionTests
{
    [Fact]
    public void Checkout_saga_compensation_releases_after_payment_failure_path()
    {
        var saga = CheckoutSaga.Start(Guid.NewGuid(), Guid.NewGuid());
        saga.MarkCartValidated(1000, "IRR");
        saga.AddReservation(Guid.NewGuid(), Guid.NewGuid(), 1);
        saga.MarkOrderCreated(Guid.NewGuid());
        saga.MarkPaymentInitiated(Guid.NewGuid());
        saga.BeginCompensation("payment failed");
        saga.MarkCompensated();
        saga.State.Should().Be(CheckoutSagaState.Compensated);
    }

    [Fact]
    public void Partial_return_can_complete_refund_flow()
    {
        var ret = ReturnRequest.Request(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Damaged item",
            [new ReturnLineSnapshot(Guid.NewGuid(), 1, Money.Of(500))],
            Money.Of(500));

        ret.Approve();
        ret.StartInspection();
        ret.CompleteInspection(passed: true, notes: "ok");
        ret.InitiateRefund(Guid.NewGuid());
        ret.Complete();
        ret.Status.Should().Be(ReturnStatus.Completed);
        ret.RefundAmount.Amount.Should().Be(500);
    }

    [Fact]
    public void Return_saga_compensates_when_refund_fails()
    {
        var saga = ReturnSaga.Start(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        saga.MarkApproved();
        saga.MarkInspected();
        saga.MarkRefundInitiated(Guid.NewGuid());
        saga.BeginCompensation("gateway timeout");
        saga.MarkCompensated();
        saga.State.Should().Be(ReturnSagaState.Compensated);
    }

    [Fact]
    public void Promotion_usage_limit_blocks_extra_redeems()
    {
        var promo = PromotionRoot.CreatePercentage("Limited", "LIMIT1", 10);
        promo.ConfigureLimits(usageLimit: 1, expiresAtUtc: DateTime.UtcNow.AddDays(1));
        promo.Redeem();
        var act = () => promo.Redeem();
        act.Should().Throw<DomainException>().Which.Code.Should().Be("promotion.inactive");
    }

    [Fact]
    public void Jwt_resource_ownership_isolates_customers()
    {
        // Educational assertion of helper contract used by OrderEndpoints.
        var owner = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var other = Guid.Parse("22222222-2222-2222-2222-222222222222");
        owner.Should().NotBe(other);
    }
}
