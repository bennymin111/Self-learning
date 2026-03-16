namespace Oms.Domain.Enums;

[Flags]
public enum Permission
{
    None = 0,
    Read = 1 << 0,
    Write = 1 << 1,
    Delete = 1 << 2,
    ManageUsers = 1 << 3,
    ManageOrders = 1 << 4,
    ViewReports = 1 << 5,

    BasicUser = Read,
    OrderManager = Read | Write | ManageOrders,
    Admin = Read | Write | Delete | ManageUsers | ManageOrders | ViewReports
}
