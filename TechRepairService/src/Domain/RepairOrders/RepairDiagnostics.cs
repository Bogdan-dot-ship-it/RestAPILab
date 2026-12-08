namespace Domain.RepairOrders;

public record RepairDiagnostics(
    int? BatteryHealthPercent,
    bool? HasWaterDamage,
    string? VisualConditionNotes,
    string? WarrantySerial)
{
    public static RepairDiagnostics Empty() => new(null, null, null, null);
}