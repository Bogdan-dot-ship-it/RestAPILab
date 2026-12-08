using Domain.Devices;
using Domain.RepairAttachments;
using Domain.RepairServiceTypes;
using Domain.Technicians;

namespace Domain.RepairOrders;

public class RepairOrder
{
    private readonly List<RepairOrderService> _services = [];
    private readonly List<RepairAttachment> _attachments = [];

    public RepairOrderId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public RepairDiagnostics Attributes { get; private set; }

    public string OrderNumber { get; private set; }
    public string DeviceModel { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public bool IsUrgent { get; private set; }
    public RepairStatus Status { get; private set; }
    public DateTime EstimatedCompletionDate { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    public DeviceId? DeviceId { get; private set; }
    public TechnicianId? TechnicianId { get; private set; }

    public IReadOnlyCollection<RepairOrderService> Services => _services.AsReadOnly();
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
        string orderNumber,
        string deviceModel,
        decimal estimatedCost,
        bool isUrgent,
        RepairStatus status,
        DateTime estimatedCompletionDate,
        RepairDiagnostics? attributes,
        DeviceId? deviceId,
        TechnicianId? technicianId,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        Title = title;
        Description = description;
        OrderNumber = orderNumber;
        DeviceModel = deviceModel;
        EstimatedCost = estimatedCost;
        IsUrgent = isUrgent;
        Status = status;
        EstimatedCompletionDate = estimatedCompletionDate;
        Attributes = attributes ?? RepairDiagnostics.Empty();
        DeviceId = deviceId;
        TechnicianId = technicianId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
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
            orderNumber,
            deviceModel,
            estimatedCost,
            isUrgent,
            status,
            estimatedCompletionDate,
            attributes,
            deviceId,
            technicianId,
            DateTime.UtcNow,
            null);

    public void UpdateDetails(
        string title,
        string description,
        RepairDiagnostics? attributes,
        string deviceModel,
        decimal estimatedCost,
        bool isUrgent,
        RepairStatus status,
        DateTime estimatedCompletionDate,
        DeviceId? deviceId,
        TechnicianId? technicianId)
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
        var desiredIds = serviceTypeIds.Distinct().ToHashSet();

        _services.RemoveAll(s => !desiredIds.Contains(s.RepairServiceTypeId));

        var existingIds = _services.Select(s => s.RepairServiceTypeId).ToHashSet();
        foreach (var id in desiredIds.Where(id => !existingIds.Contains(id)))
        {
            _services.Add(RepairOrderService.New(Id, id));
        }
    }
}