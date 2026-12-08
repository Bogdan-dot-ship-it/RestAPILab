using Domain.RepairOrders;

namespace Domain.RepairServiceTypes;

public class RepairServiceType
{
    public RepairServiceTypeId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }

    private readonly List<RepairOrderService> _repairOrderServices = [];
    public IReadOnlyCollection<RepairOrderService> RepairOrderServices => _repairOrderServices.AsReadOnly();

    private RepairServiceType(RepairServiceTypeId id, string name, DateTime createdAt)
        => (Id, Name, CreatedAt) = (id, name, createdAt);

    public static RepairServiceType New(RepairServiceTypeId id, string name)
        => new(id, name, DateTime.UtcNow);
}