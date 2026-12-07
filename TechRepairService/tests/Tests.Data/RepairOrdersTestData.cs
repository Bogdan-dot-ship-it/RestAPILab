using Domain.RepairOrders;

namespace Tests.Data;

public static class RepairOrdersTestData
{
    public static readonly Guid FirstDeviceId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SecondDeviceId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static readonly Guid FirstTechnicianId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid SecondTechnicianId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static RepairOrder FirstOrder() => RepairOrder.New(
        RepairOrderId.New(),
        "ORD-1001",
        "Apple iPhone 15 Pro",
        2500.00m,
        isUrgent: true,
        RepairStatus.Received,
        new DateTime(2026, 2, 10, 12, 0, 0, DateTimeKind.Utc),
        deviceId: FirstDeviceId,
        technicianId: FirstTechnicianId);

    public static RepairOrder SecondOrder() => RepairOrder.New(
        RepairOrderId.New(),
        "ORD-2002",
        "Asus ROG Strix G15",
        6800.50m,
        isUrgent: false,
        RepairStatus.InProgress,
        new DateTime(2026, 3, 15, 14, 0, 0, DateTimeKind.Utc),
        deviceId: SecondDeviceId,
        technicianId: SecondTechnicianId);

    public static RepairOrder ThirdOrder() => RepairOrder.New(
        RepairOrderId.New(),
        "ORD-3003",
        "Apple MacBook Air M2",
        4200.00m,
        isUrgent: false,
        RepairStatus.Completed,
        new DateTime(2026, 4, 20, 16, 0, 0, DateTimeKind.Utc),
        deviceId: FirstDeviceId,
        technicianId: SecondTechnicianId);

    public static RepairOrder FourthOrder() => RepairOrder.New(
        RepairOrderId.New(),
        "ORD-4004",
        "Samsung Galaxy S24 Ultra",
        1200.00m,
        isUrgent: true,
        RepairStatus.Cancelled,
        new DateTime(2026, 5, 25, 18, 0, 0, DateTimeKind.Utc),
        deviceId: SecondDeviceId,
        technicianId: FirstTechnicianId);
}
