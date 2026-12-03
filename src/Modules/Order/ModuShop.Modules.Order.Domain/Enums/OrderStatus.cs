
namespace ModuShop.Modules.Order.Domain.Enums;

public enum OrderStatus
{
    PendingPayment = 0,
    Paid = 1,
    Confirmed = 2,
    Cancelled = 3,
    Completed = 4
}
