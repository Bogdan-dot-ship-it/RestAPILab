using Domain.RepairOrders;

namespace Api.Dtos.RepairOrders;

public record SearchRepairOrderDto(
    string? OrderNumber = null,
    string? DeviceModel = null,
    Guid? DeviceId = null,
    Guid? TechnicianId = null,
    decimal? CostFrom = null,
    decimal? CostTo = null,
    bool? IsUrgent = null,
    RepairStatus? Status = null,
    DateTime? CompletionDateFrom = null,
    DateTime? CompletionDateTo = null,
    DateTime? CreatedAtFrom = null,
    DateTime? CreatedAtTo = null);