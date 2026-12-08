using Domain.Devices;
using Domain.RepairAttachments;
using Domain.RepairServiceTypes;
using Domain.Technicians;

namespace Domain.RepairOrders;

public class RepairOrder
{
    public RepairOrderId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public RepairDiagnostics Attributes { get; private set; }

    public DeviceId? DeviceId { get; private set; }
    public TechnicianId? TechnicianId { get; private set; }
    public string OrderNumber { get; private set; }
    public string DeviceModel { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public bool IsUrgent { get; private set; }
    public RepairStatus Status { get; private set; }
    public DateTime EstimatedCompletionDate { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<RepairOrderService> _services = [];
    public IReadOnlyCollection<RepairOrderService> Services => _services.AsReadOnly();

    private readonly List<RepairAttachment> _attachments = [];
    public IReadOnlyCollection<RepairAttachment> Attachments => _attachments.AsReadOnly();

    private RepairOrder()
    {
        Id = RepairOrderId.Empty();
        Title = string.Empty;
        Description = string.Empty;
        Attributes = RepairDiagnostics.Empty();
        OrderNumber = string.Empty;
        DeviceModel = string.Empty;
    }

    private RepairOrder(
        RepairOrderId id,
        string title,
        string description,
        RepairDiagnostics attributes,
        DeviceId? deviceId,
        TechnicianId? technicianId,
        string orderNumber,
        string deviceModel,
        decimal estimatedCost,
        bool isUrgent,
        RepairStatus status,
        DateTime estimatedCompletionDate,
        DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Attributes = attributes;
        DeviceId = deviceId;
        TechnicianId = technicianId;
        OrderNumber = orderNumber;
        DeviceModel = deviceModel;
        EstimatedCost = estimatedCost;
        IsUrgent = isUrgent;
        Status = status;
        EstimatedCompletionDate = estimatedCompletionDate;
        CreatedAt = createdAt;
        UpdatedAt = null;
    }

    public static RepairOrder New(
        RepairOrderId id,
        string title,
        string description,
        string orderNumber,
        string deviceModel,
        decimal estimatedCost,
        bool isUrgent,
        RepairStatus status,
        DateTime estimatedCompletionDate,
        RepairDiagnostics? attributes = null,
        DeviceId? deviceId = null,
        TechnicianId? technicianId = null)
        => new(
            id,
            title,
            description,
            attributes ?? RepairDiagnostics.Empty(),
            deviceId,
            technicianId,
            orderNumber,
            deviceModel,
            estimatedCost,
            isUrgent,
            status,
            estimatedCompletionDate,
            DateTime.UtcNow);

    public void UpdateDetails(
        string title,
        string description,
        RepairDiagnostics? attributes,
        string deviceModel,
        decimal estimatedCost,
        bool isUrgent,
        RepairStatus status,
        DateTime estimatedCompletionDate,
        DeviceId? deviceId = null,
        TechnicianId? technicianId = null)
    {
        Title = title;
        Description = description;
        Attributes = attributes ?? RepairDiagnostics.Empty();
        DeviceModel = deviceModel;
        EstimatedCost = estimatedCost;
        IsUrgent = isUrgent;
        Status = status;
        EstimatedCompletionDate = estimatedCompletionDate;
        DeviceId = deviceId;
        TechnicianId = technicianId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SyncServices(IEnumerable<RepairServiceTypeId> serviceTypeIds)
    {
        var targetIds = serviceTypeIds.ToHashSet();

        _services.RemoveAll(link => !targetIds.Contains(link.RepairServiceTypeId));

        var existingIds = _services.Select(link => link.RepairServiceTypeId).ToHashSet();
        foreach (var id in targetIds.Where(id => !existingIds.Contains(id)))
        {
            _services.Add(RepairOrderService.New(Id, id));
        }

        UpdatedAt = DateTime.UtcNow;
    }
}