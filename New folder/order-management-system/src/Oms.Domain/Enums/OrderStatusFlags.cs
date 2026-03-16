namespace Oms.Domain.Enums;

[Flags]
public enum OrderStatusFlags
{
    None = 0,
    PaymentReceived = 1 << 0,   // 1
    InventoryReserved = 1 << 1, // 2
    Packed = 1 << 2,            // 4
    Shipped = 1 << 3,           // 8
    Delivered = 1 << 4,         // 16
    ReadyForShipment = PaymentReceived | InventoryReserved | Packed // 7
}
