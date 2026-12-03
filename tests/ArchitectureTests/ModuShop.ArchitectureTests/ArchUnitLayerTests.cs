using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace ModuShop.ArchitectureTests;

/// <summary>
/// ArchUnitNET layer/module dependency rules for the modular monolith.
/// </summary>
public sealed class ArchUnitLayerTests
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(ModuShop.BuildingBlocks.Domain.Abstractions.Entity<>).Assembly,
            typeof(ModuShop.BuildingBlocks.Application.Abstractions.Messaging.ICommand).Assembly,
            typeof(ModuShop.BuildingBlocks.Infrastructure.Persistence.ModuleDbContextBase).Assembly,
            typeof(ModuShop.BuildingBlocks.Contracts.IntegrationEvents.IIntegrationEvent).Assembly,
            typeof(ModuShop.Modules.Inventory.Domain.Entities.StockItem).Assembly,
            typeof(ModuShop.Modules.Inventory.Application.Abstractions.IStockItemRepository).Assembly,
            typeof(ModuShop.Modules.Inventory.Infrastructure.Persistence.InventoryDbContext).Assembly,
            typeof(ModuShop.Modules.Order.Domain.Entities.CustomerOrder).Assembly,
            typeof(ModuShop.Modules.Order.Application.Abstractions.IOrderRepository).Assembly,
            typeof(ModuShop.Modules.Order.Infrastructure.Persistence.OrderDbContext).Assembly,
            typeof(ModuShop.Modules.Payment.Domain.Entities.PaymentTransaction).Assembly,
            typeof(ModuShop.Modules.Payment.Application.Abstractions.IPaymentRepository).Assembly,
            typeof(ModuShop.Modules.Payment.Infrastructure.Persistence.PaymentDbContext).Assembly,
            typeof(ModuShop.Modules.Catalog.Domain.Entities.Product).Assembly,
            typeof(ModuShop.Modules.Catalog.Application.Abstractions.IProductRepository).Assembly,
            typeof(ModuShop.Modules.Catalog.Infrastructure.Persistence.CatalogDbContext).Assembly)
        .Build();

    [Fact]
    public void Domain_does_not_reference_Infrastructure()
    {
        Types().That().ResideInNamespace(@"^ModuShop\..*\.Domain(\.|$)", true)
            .Should().NotDependOnAny(
                Types().That().ResideInNamespace(@"^ModuShop\..*\.Infrastructure(\.|$)", true))
            .Check(Architecture);
    }

    [Fact]
    public void Application_does_not_reference_Infrastructure()
    {
        Types().That().ResideInNamespace(@"^ModuShop\..*\.Application(\.|$)", true)
            .Should().NotDependOnAny(
                Types().That().ResideInNamespace(@"^ModuShop\..*\.Infrastructure(\.|$)", true))
            .Check(Architecture);
    }

    [Fact]
    public void Modules_do_not_reference_other_modules_Infrastructure()
    {
        var inventoryInfra = Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Inventory\.Infrastructure(\.|$)", true);
        var orderInfra = Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Order\.Infrastructure(\.|$)", true);
        var paymentInfra = Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Payment\.Infrastructure(\.|$)", true);
        var catalogInfra = Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Catalog\.Infrastructure(\.|$)", true);

        Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Inventory(\.|$)", true)
            .Should().NotDependOnAny(orderInfra)
            .AndShould().NotDependOnAny(paymentInfra)
            .AndShould().NotDependOnAny(catalogInfra)
            .Check(Architecture);

        Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Order(\.|$)", true)
            .Should().NotDependOnAny(inventoryInfra)
            .AndShould().NotDependOnAny(paymentInfra)
            .AndShould().NotDependOnAny(catalogInfra)
            .Check(Architecture);

        Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Payment(\.|$)", true)
            .Should().NotDependOnAny(inventoryInfra)
            .AndShould().NotDependOnAny(orderInfra)
            .AndShould().NotDependOnAny(catalogInfra)
            .Check(Architecture);

        Types().That().ResideInNamespace(@"^ModuShop\.Modules\.Catalog(\.|$)", true)
            .Should().NotDependOnAny(inventoryInfra)
            .AndShould().NotDependOnAny(orderInfra)
            .AndShould().NotDependOnAny(paymentInfra)
            .Check(Architecture);
    }

    [Fact]
    public void BuildingBlocks_do_not_reference_Modules()
    {
        Types().That().ResideInNamespace(@"^ModuShop\.BuildingBlocks(\.|$)", true)
            .Should().NotDependOnAny(
                Types().That().ResideInNamespace(@"^ModuShop\.Modules(\.|$)", true))
            .Check(Architecture);
    }
}
