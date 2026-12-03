namespace ModuShop.Modules.Return.Domain.Enums;

public enum ReturnStatus
{
    Requested = 0,
    Approved = 1,
    Rejected = 2,
    Inspecting = 3,
    Inspected = 4,
    RefundInitiated = 5,
    Completed = 6,
    Compensated = 7
}
