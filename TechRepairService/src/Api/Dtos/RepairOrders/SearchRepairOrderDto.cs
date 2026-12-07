using Domain.RepairOrders;

namespace Api.Dtos.RepairOrders;

public record SearchRepairOrderDto(
    string? TicketNumber = null,
    string? ProblemDescription = null,
    Guid? ClientId = null,
    Guid? DeviceId = null,
    Guid? TechnicianId = null,
    RepairStatus? Status = null,
    bool? IsWarranty = null,
    decimal? CostFrom = null,
    decimal? CostTo = null,
    DateTime? AcceptedAtFrom = null,
    DateTime? AcceptedAtTo = null,
    DateTime? CreatedAtFrom = null,
    DateTime? CreatedAtTo = null);