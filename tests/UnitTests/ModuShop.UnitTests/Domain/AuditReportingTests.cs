using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Audit.Domain.Entities;
using ModuShop.Modules.Reporting.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class AuditReportingTests
{
    [Fact]
    public void Audit_entry_requires_event_type()
    {
        var act = () => AuditEntry.Record("", "Payment", Guid.NewGuid(), "{}");
        act.Should().Throw<DomainException>().Which.Code.Should().Be("audit.event_type_required");
    }

    [Fact]
    public void Daily_sales_accumulates_payments()
    {
        var snapshot = DailySalesSnapshot.Create(DateOnly.FromDateTime(DateTime.UtcNow), "IRR");
        snapshot.ApplyPayment(Money.Of(1000));
        snapshot.ApplyPayment(Money.Of(500));
        snapshot.PaidOrderCount.Should().Be(2);
        snapshot.GrossAmount.Should().Be(1500);
    }

    [Fact]
    public void Daily_sales_rejects_currency_mismatch()
    {
        var snapshot = DailySalesSnapshot.Create(DateOnly.FromDateTime(DateTime.UtcNow), "IRR");
        var act = () => snapshot.ApplyPayment(Money.Of(10, "USD"));
        act.Should().Throw<DomainException>().Which.Code.Should().Be("reporting.currency_mismatch");
    }
}
