using Microsoft.Extensions.Logging;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Inventory.Infrastructure.Jobs;

/// <summary>
/// Hangfire recurring job: releases active inventory reservations past ExpiresAtUtc.
/// </summary>
public sealed class ExpireReservationsJob
{
    private readonly IInventoryModuleApi _inventory;
    private readonly ILogger<ExpireReservationsJob> _logger;

    public ExpireReservationsJob(IInventoryModuleApi inventory, ILogger<ExpireReservationsJob> logger)
    {
        _inventory = inventory;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var releasedUnits = await _inventory.ExpireDueReservationsAsync(DateTime.UtcNow, cancellationToken);
        if (releasedUnits > 0)
            _logger.LogInformation("Expired inventory reservations released {Units} units.", releasedUnits);
    }
}
