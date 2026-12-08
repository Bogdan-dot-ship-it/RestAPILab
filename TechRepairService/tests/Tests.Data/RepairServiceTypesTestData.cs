using Domain.RepairServiceTypes;

namespace Tests.Data;

public static class RepairServiceTypesTestData
{
    public static RepairServiceType DiagnosticsServiceType()
        => RepairServiceType.New(RepairServiceTypeId.New(), "Hardware Diagnostics");

    public static RepairServiceType ScreenReplacementServiceType()
        => RepairServiceType.New(RepairServiceTypeId.New(), "Screen Replacement");

    public static RepairServiceType BatteryReplacementServiceType()
        => RepairServiceType.New(RepairServiceTypeId.New(), "Battery Replacement");
}