using Domain.RepairOrders;

namespace Api.Dtos;

public record RepairDiagnosticsDto(
    int? BatteryHealthPercent = null,
    bool? HasWaterDamage = null,
    string? VisualConditionNotes = null,
    string? WarrantySerial = null)
{
    public static RepairDiagnosticsDto FromDomainModel(RepairDiagnostics diagnostics)
        => new(
            diagnostics.BatteryHealthPercent,
            diagnostics.HasWaterDamage,
            diagnostics.VisualConditionNotes,
            diagnostics.WarrantySerial);

    public RepairDiagnostics ToDomainModel()
        => new(BatteryHealthPercent, HasWaterDamage, VisualConditionNotes, WarrantySerial);
}

public record RepairOrderDto(
    Guid Id,
    string Title,
    string Description,
    RepairDiagnosticsDto Attributes,
    IReadOnlyList<RepairServiceTypeDto> ServiceTypes,
    IReadOnlyList<RepairAttachmentDto> Attachments,
    string OrderNumber,
    string DeviceModel,
    decimal EstimatedCost,
    bool IsUrgent,
    RepairStatus Status,
    DateTime EstimatedCompletionDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? DeviceId = null,
    Guid? TechnicianId = null)
{
    public static RepairOrderDto FromDomainModel(RepairOrder order)
        => new(
            order.Id.Value,
            order.Title,
            order.Description,
            RepairDiagnosticsDto.FromDomainModel(order.Attributes),
            order.Services
                .Where(s => s.RepairServiceType is not null)
                .Select(s => RepairServiceTypeDto.FromDomainModel(s.RepairServiceType))
                .ToList(),
            order.Attachments
                .Select(RepairAttachmentDto.FromDomainModel)
                .ToList(),
            order.OrderNumber,
            order.DeviceModel,
            order.EstimatedCost,
            order.IsUrgent,
            order.Status,
            order.EstimatedCompletionDate,
            order.CreatedAt,
            order.UpdatedAt,
            order.DeviceId?.Value,
            order.TechnicianId?.Value);
}

public record CreateRepairOrderDto(
    string Title,
    string Description,
    IReadOnlyCollection<Guid> ServiceTypeIds,
    string OrderNumber,
    string DeviceModel,
    decimal EstimatedCost,
    bool IsUrgent,
    RepairStatus Status,
    DateTime EstimatedCompletionDate,
    RepairDiagnosticsDto? Attributes = null,
    Guid? DeviceId = null,
    Guid? TechnicianId = null);

public record UpdateRepairOrderDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyCollection<Guid> ServiceTypeIds,
    string OrderNumber,
    string DeviceModel,
    decimal EstimatedCost,
    bool IsUrgent,
    RepairStatus Status,
    DateTime EstimatedCompletionDate,
    RepairDiagnosticsDto? Attributes = null,
    Guid? DeviceId = null,
    Guid? TechnicianId = null);