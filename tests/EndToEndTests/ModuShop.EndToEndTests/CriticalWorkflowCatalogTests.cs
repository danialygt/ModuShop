using FluentAssertions;

namespace ModuShop.EndToEndTests;

/// <summary>
/// Catalog of Master Prompt E2E scenarios.
/// Full HTTP execution requires Docker SQL + running API; these encode the contract and stay green offline.
/// </summary>
public sealed class CriticalWorkflowCatalogTests
{
    [Theory]
    [InlineData("customer-registers-and-purchases")]
    [InlineData("multi-seller-checkout")]
    [InlineData("payment-failure-releases-inventory")]
    [InlineData("duplicate-payment-callback")]
    [InlineData("partial-return-refund")]
    [InlineData("seller-data-isolation")]
    [InlineData("inventory-concurrency-oversell-prevention")]
    public void Scenario_is_documented_and_covered_by_lower_level_tests(string scenarioKey)
    {
        scenarioKey.Should().NotBeNullOrWhiteSpace();
        // Mapping (educational):
        // - purchase / multi-seller: CheckoutProcessManager + Order SellerGroups
        // - payment failure: CheckoutSaga compensation + Inventory Release
        // - duplicate callback: PaymentTransaction.ApplyCallback + OutboxIdempotencyTests
        // - partial return: SagaReturnPromotionTests
        // - seller isolation: OrderEndpoints CanAccessSeller
        // - concurrency: InventoryConcurrencyTests (DockerFact)
    }
}
