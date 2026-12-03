using System.Security.Claims;
using FluentAssertions;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.Modules.Order.Presentation;
using Moq;

namespace ModuShop.UnitTests.Security;

public class OrderAuthorizationTests
{
    [Fact]
    public void Customer_cannot_access_another_customers_orders()
    {
        var userId = Guid.NewGuid();
        var other = Guid.NewGuid();
        var user = Principal(userId, "Customer");
        OrderAuthorization.CanAccessCustomer(user, userId).Should().BeTrue();
        OrderAuthorization.CanAccessCustomer(user, other).Should().BeFalse();
    }

    [Fact]
    public void Support_can_view_customer_orders_but_is_not_admin()
    {
        var user = Principal(Guid.NewGuid(), "Support");
        OrderAuthorization.CanAccessCustomer(user, Guid.NewGuid()).Should().BeTrue();
        user.IsInRole("Admin").Should().BeFalse();
    }

    [Fact]
    public async Task Seller_cannot_access_another_sellers_orders()
    {
        var owner = Guid.NewGuid();
        var sellerId = Guid.NewGuid();
        var foreignSeller = Guid.NewGuid();
        var user = Principal(owner, "Seller");

        var sellers = new Mock<ISellerModuleApi>();
        sellers.Setup(s => s.IsOwnedByUserAsync(sellerId, owner, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        sellers.Setup(s => s.IsOwnedByUserAsync(foreignSeller, owner, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        (await OrderAuthorization.CanAccessSellerAsync(user, sellerId, sellers.Object)).Should().BeTrue();
        (await OrderAuthorization.CanAccessSellerAsync(user, foreignSeller, sellers.Object)).Should().BeFalse();
    }

    private static ClaimsPrincipal Principal(Guid userId, params string[] roles)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId.ToString()) };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "Test"));
    }
}
