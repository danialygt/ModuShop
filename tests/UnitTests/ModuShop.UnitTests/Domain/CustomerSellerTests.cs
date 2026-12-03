using FluentAssertions;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Customer.Domain.Entities;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.UnitTests.Domain;

public class CustomerSellerTests
{
    [Fact]
    public void Customer_requires_valid_email()
    {
        var act = () => CustomerProfile.Create(Guid.NewGuid(), "Ali", "not-an-email");
        act.Should().Throw<DomainException>().Which.Code.Should().Be("customer.email_invalid");
    }

    [Fact]
    public void Customer_default_address_is_unique()
    {
        var customer = CustomerProfile.Create(Guid.NewGuid(), "Ali", "ali@modushop.local");
        customer.AddAddress("Home", "Street 1", "Tehran", "1000", makeDefault: true);
        customer.AddAddress("Work", "Street 2", "Tehran", "1001", makeDefault: true);

        customer.Addresses.Count(a => a.IsDefault).Should().Be(1);
        customer.Addresses.Single(a => a.IsDefault).Title.Should().Be("Work");
    }

    [Fact]
    public void Seller_ownership_check_works()
    {
        var owner = Guid.NewGuid();
        var seller = SellerStore.Register(owner, "Blue Shop");
        seller.Approve();

        seller.IsOwnedBy(owner).Should().BeTrue();
        seller.IsOwnedBy(Guid.NewGuid()).Should().BeFalse();
        seller.Status.Should().Be(SellerStatus.Approved);
    }
}
