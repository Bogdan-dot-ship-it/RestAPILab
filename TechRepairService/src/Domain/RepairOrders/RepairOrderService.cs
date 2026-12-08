using Domain.RepairServiceTypes;

namespace Domain.RepairOrders;

public class RepairOrderService
{
    public RepairOrderId RepairOrderId { get; private set; } = null!;
    public RepairOrder RepairOrder { get; private set; } = null!;

    public RepairServiceTypeId RepairServiceTypeId { get; private set; } = null!;
    public RepairServiceType RepairServiceType { get; private set; } = null!;

    private RepairOrderService() { }

    private RepairOrderService(RepairOrderId repairOrderId, RepairServiceTypeId repairServiceTypeId)
    {
        RepairOrderId = repairOrderId;
        RepairServiceTypeId = repairServiceTypeId;
    }

    public static RepairOrderService New(RepairOrderId repairOrderId, RepairServiceTypeId repairServiceTypeId)
        => new(repairOrderId, repairServiceTypeId);
}