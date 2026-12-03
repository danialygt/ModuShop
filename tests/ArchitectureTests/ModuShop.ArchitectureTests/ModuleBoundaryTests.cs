using System.Reflection;
using FluentAssertions;
using Xunit;

namespace ModuShop.ArchitectureTests;

/// <summary>
/// Lightweight architecture guards without brittle ArchUnitNET fluent API mismatches.
/// </summary>
public class ModuleBoundaryTests
{
    private static readonly Assembly[] ModuleAssemblies = LoadModuShopAssemblies();

    [Fact]
    public void Domain_Assemblies_Should_Not_Reference_Infrastructure()
    {
        foreach (var assembly in ModuleAssemblies.Where(a => a.GetName().Name!.EndsWith(".Domain")))
        {
            var refs = assembly.GetReferencedAssemblies().Select(r => r.Name!).ToList();
            refs.Should().NotContain(r => r.Contains(".Infrastructure", StringComparison.Ordinal),
                because: $"{assembly.GetName().Name} must stay persistence-ignorant");
        }
    }

    [Fact]
    public void Application_Assemblies_Should_Not_Reference_Infrastructure()
    {
        foreach (var assembly in ModuleAssemblies.Where(a => a.GetName().Name!.EndsWith(".Application")))
        {
            var refs = assembly.GetReferencedAssemblies().Select(r => r.Name!).ToList();
            refs.Should().NotContain(r => r.Contains(".Infrastructure", StringComparison.Ordinal),
                because: $"{assembly.GetName().Name} must depend on abstractions only");
        }
    }

    [Fact]
    public void BuildingBlocks_Should_Not_Reference_Business_Modules()
    {
        var buildingBlocks = ModuleAssemblies
            .Where(a => a.GetName().Name!.StartsWith("ModuShop.BuildingBlocks", StringComparison.Ordinal));

        foreach (var assembly in buildingBlocks)
        {
            var refs = assembly.GetReferencedAssemblies().Select(r => r.Name!).ToList();
            refs.Should().NotContain(r => r.StartsWith("ModuShop.Modules.", StringComparison.Ordinal),
                because: $"{assembly.GetName().Name} must remain business-agnostic");
        }
    }

    [Fact]
    public void Modules_Should_Not_Reference_Other_Modules_Infrastructure()
    {
        var infraNames = ModuleAssemblies
            .Select(a => a.GetName().Name!)
            .Where(n => n.StartsWith("ModuShop.Modules.", StringComparison.Ordinal) && n.EndsWith(".Infrastructure"))
            .ToHashSet(StringComparer.Ordinal);

        foreach (var assembly in ModuleAssemblies.Where(a =>
                     a.GetName().Name!.StartsWith("ModuShop.Modules.", StringComparison.Ordinal)))
        {
            var name = assembly.GetName().Name!;
            var ownInfra = name.Replace(".Domain", ".Infrastructure")
                .Replace(".Application", ".Infrastructure")
                .Replace(".Presentation", ".Infrastructure");

            foreach (var reference in assembly.GetReferencedAssemblies().Select(r => r.Name!))
            {
                if (!infraNames.Contains(reference))
                    continue;

                // A module may reference only its own Infrastructure from Presentation (composition),
                // never another module's Infrastructure.
                if (name.EndsWith(".Presentation") && reference == ownInfra)
                    continue;

                reference.Should().Be(ownInfra,
                    because: $"{name} must not reference foreign infrastructure {reference}");
            }
        }
    }

    private static Assembly[] LoadModuShopAssemblies()
    {
        var root = AppContext.BaseDirectory;
        foreach (var dll in Directory.GetFiles(root, "ModuShop.*.dll"))
        {
            try { Assembly.LoadFrom(dll); } catch { /* ignore */ }
        }

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.GetName().Name?.StartsWith("ModuShop", StringComparison.Ordinal) == true)
            .ToArray();
    }
}
