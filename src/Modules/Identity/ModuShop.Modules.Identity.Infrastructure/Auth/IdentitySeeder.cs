using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModuShop.Modules.Identity.Domain.Authorization;
using ModuShop.Modules.Identity.Infrastructure.Identity;
using ModuShop.Modules.Identity.Infrastructure.Persistence;

namespace ModuShop.Modules.Identity.Infrastructure.Auth;

public static class IdentitySeeder
{
    public const string DemoAdminEmail = "admin@modushop.local";
    public const string DemoSellerEmail = "seller@modushop.local";
    public const string DemoCustomerEmail = "customer@modushop.local";
    public const string DemoPassword = "ModuShop_Demo1!";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

        // Schema is applied by DatabaseInitializer (MigrateAsync). Seeder only inserts demo users/roles.

        foreach (var roleName in AppRoles.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(new IdentityRole<Guid>
            {
                Id = Guid.NewGuid(),
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            });

            if (!result.Succeeded)
                logger.LogWarning("Failed to seed role {Role}: {Errors}", roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        await EnsureUserAsync(userManager, logger, DemoAdminEmail, "ModuShop Admin", AppRoles.Admin);
        await EnsureUserAsync(userManager, logger, DemoSellerEmail, "Demo Seller", AppRoles.Seller);
        await EnsureUserAsync(userManager, logger, DemoCustomerEmail, "Demo Customer", AppRoles.Customer);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string email,
        string displayName,
        string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
            return;

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName
        };

        var create = await userManager.CreateAsync(user, DemoPassword);
        if (!create.Succeeded)
        {
            logger.LogWarning("Failed to seed user {Email}: {Errors}", email, string.Join(", ", create.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(user, role);
        logger.LogInformation("Seeded demo user {Email} with role {Role}", email, role);
    }
}
