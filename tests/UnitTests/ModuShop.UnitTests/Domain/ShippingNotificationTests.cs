using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Notification.Domain.Entities;
using ModuShop.Modules.Shipping.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class ShippingNotificationTests
{
    [Fact]
    public void Shipment_requires_items()
    {
        var act = () => Shipment.Create(Guid.NewGuid(), Guid.NewGuid(), Array.Empty<Guid>());
        act.Should().Throw<DomainException>().Which.Code.Should().Be("shipping.items_required");
    }

    [Fact]
    public void Shipment_delivery_requires_in_transit()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), Guid.NewGuid(), [Guid.NewGuid()]);
        var act = () => shipment.ConfirmDelivery();
        act.Should().Throw<DomainException>().Which.Code.Should().Be("shipping.invalid_transition");
    }

    [Fact]
    public void Notification_can_retry_after_failure()
    {
        var message = NotificationMessage.Enqueue(Guid.NewGuid(), NotificationChannel.Email, "order.paid", "{}");
        message.MarkFailed("smtp timeout");
        message.CanRetry().Should().BeTrue();
        message.MarkSent();
        message.Status.Should().Be(NotificationStatus.Sent);
    }
}
