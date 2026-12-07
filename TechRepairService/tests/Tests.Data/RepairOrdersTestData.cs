using Domain.Clients;
using Domain.Devices;
using Domain.RepairOrders;
using Domain.Technicians;

namespace Tests.Data;

public static class RepairOrdersTestData
{
    public static RepairOrder FirstOrder(ClientId clientId, DeviceId deviceId, TechnicianId technicianId) =>
        RepairOrder.New(
            RepairOrderId.New(),
            "REP-1001",
            clientId,
            deviceId,
            technicianId,
            "Cracked OLED display replacement",
            RepairStatus.Pending,
            estimatedCost: 2500.00m,
            isWarranty: true,
            acceptedAt: new DateTime(2026, 1, 10, 10, 0, 0, DateTimeKind.Utc));

    public static RepairOrder SecondOrder(ClientId clientId, DeviceId deviceId, TechnicianId technicianId) =>
        RepairOrder.New(
            RepairOrderId.New(),
            "REP-2002",
            clientId,
            deviceId,
            technicianId,
            "Liquid damage motherboard cleaning",
            RepairStatus.InProgress,
            estimatedCost: 6800.50m,
            isWarranty: false,
            acceptedAt: new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc));

    public static RepairOrder ThirdOrder(ClientId clientId, DeviceId deviceId, TechnicianId technicianId) =>
        RepairOrder.New(
            RepairOrderId.New(),
            "REP-3003",
            clientId,
            deviceId,
            technicianId,
            "Battery and charging port replacement",
            RepairStatus.Completed,
            estimatedCost: 4200.00m,
            isWarranty: false,
            acceptedAt: new DateTime(2026, 3, 20, 14, 0, 0, DateTimeKind.Utc));

    public static RepairOrder FourthOrder(ClientId clientId, DeviceId deviceId, TechnicianId technicianId) =>
        RepairOrder.New(
            RepairOrderId.New(),
            "REP-4004",
            clientId,
            deviceId,
            technicianId,
            "Diagnostics only — cancelled by client",
            RepairStatus.Cancelled,
            estimatedCost: 0.00m,
            isWarranty: true,
            acceptedAt: new DateTime(2026, 4, 25, 16, 0, 0, DateTimeKind.Utc));
}