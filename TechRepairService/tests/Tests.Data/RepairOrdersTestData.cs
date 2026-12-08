using Domain.Clients;
using Domain.Devices;
using Domain.RepairOrders;
using Domain.Technicians;

namespace Tests.Data;

public static class RepairOrdersTestData
{
    public static readonly ClientId DefaultClientId = new(Guid.Parse("11111111-1111-1111-1111-111111111111"));
    public static readonly DeviceId FirstDeviceId = new(Guid.Parse("22222222-2222-2222-2222-222222222221"));
    public static readonly DeviceId SecondDeviceId = new(Guid.Parse("22222222-2222-2222-2222-222222222222"));
    public static readonly TechnicianId FirstTechnicianId = new(Guid.Parse("33333333-3333-3333-3333-333333333331"));
    public static readonly TechnicianId SecondTechnicianId = new(Guid.Parse("33333333-3333-3333-3333-333333333332"));

    public static RepairOrder FirstTestRepairOrder(
        DeviceId? deviceId = null,
        TechnicianId? technicianId = null)
        => RepairOrder.New(
            id: RepairOrderId.New(),
            title: "iPhone 15 Pro Screen Replacement",
            description: "Cracked OLED display assembly replacement and TrueTone calibration.",
            orderNumber: "ORD-2026-001",
            deviceModel: "iPhone 15 Pro",
            estimatedCost: 12500.00m,
            isUrgent: true,
            status: RepairStatus.Received,
            estimatedCompletionDate: DateTime.UtcNow.AddDays(3),
            attributes: new RepairDiagnostics(
                BatteryHealthPercent: 89,
                HasWaterDamage: false,
                VisualConditionNotes: "Slight scratches on frame",
                WarrantySerial: "SN-IP15P-8841"),
            deviceId: deviceId ?? FirstDeviceId,
            technicianId: technicianId ?? FirstTechnicianId);

    public static RepairOrder SecondTestRepairOrder(
        DeviceId? deviceId = null,
        TechnicianId? technicianId = null)
        => RepairOrder.New(
            id: RepairOrderId.New(),
            title: "MacBook Air M2 Thermal Maintenance",
            description: "Full dust cleaning, thermal paste replacement and battery diagnostics.",
            orderNumber: "ORD-2026-002",
            deviceModel: "MacBook Air M2",
            estimatedCost: 2800.00m,
            isUrgent: false,
            status: RepairStatus.InProgress,
            estimatedCompletionDate: DateTime.UtcNow.AddDays(5),
            attributes: new RepairDiagnostics(
                BatteryHealthPercent: 94,
                HasWaterDamage: false,
                VisualConditionNotes: "Clean body",
                WarrantySerial: "SN-MBA-3310"),
            deviceId: deviceId ?? SecondDeviceId,
            technicianId: technicianId ?? SecondTechnicianId);

    public static RepairOrder ExtraTestRepairOrder(
        string orderNumber,
        string title,
        DeviceId? deviceId = null,
        TechnicianId? technicianId = null)
        => RepairOrder.New(
            id: RepairOrderId.New(),
            title: title,
            description: "Standard hardware diagnostics and component verification.",
            orderNumber: orderNumber,
            deviceModel: "Samsung Galaxy S24",
            estimatedCost: 4500.00m,
            isUrgent: false,
            status: RepairStatus.Received,
            estimatedCompletionDate: DateTime.UtcNow.AddDays(2),
            attributes: RepairDiagnostics.Empty(),
            deviceId: deviceId,
            technicianId: technicianId);
}