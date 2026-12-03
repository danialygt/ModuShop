namespace ModuShop.Modules.Identity.Domain.Authorization;

public static class Permissions
{
    public const string OrdersRead = "orders.read";
    public const string OrdersWrite = "orders.write";
    public const string CatalogManage = "catalog.manage";
    public const string InventoryManage = "inventory.manage";
    public const string PaymentsManage = "payments.manage";
    public const string ReturnsApprove = "returns.approve";
    public const string ReturnsInspect = "returns.inspect";
    public const string ReturnsRefund = "returns.refund";
    public const string UsersManage = "users.manage";
    public const string SupportTickets = "support.tickets";

    public static IReadOnlyDictionary<string, string[]> RoleMap { get; } = new Dictionary<string, string[]>
    {
        [AppRoles.Customer] =
        [
            OrdersRead,
            OrdersWrite
        ],
        [AppRoles.Seller] =
        [
            OrdersRead,
            CatalogManage,
            InventoryManage,
            ReturnsInspect
        ],
        [AppRoles.Support] =
        [
            OrdersRead,
            ReturnsApprove,
            ReturnsInspect,
            SupportTickets
        ],
        [AppRoles.Admin] =
        [
            OrdersRead,
            OrdersWrite,
            CatalogManage,
            InventoryManage,
            PaymentsManage,
            ReturnsApprove,
            ReturnsInspect,
            ReturnsRefund,
            UsersManage,
            SupportTickets
        ]
    };
}
