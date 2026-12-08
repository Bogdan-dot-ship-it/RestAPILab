using Domain.Devices;
using Domain.RepairOrders;
using Domain.Technicians;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IRepairOrderQueries
{
    Task<IReadOnlyList<RepairOrder>> GetAll(CancellationToken cancellationToken);
    Task<Option<RepairOrder>> GetById(RepairOrderId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<RepairOrder>> Filter(
        string? orderNumber,
        string? deviceModel,
        DeviceId? deviceId,
        TechnicianId? technicianId,
        decimal? costFrom,
        decimal? costTo,
        bool? isUrgent,
        RepairStatus? status,
        DateTime? completionDateFrom,
        DateTime? completionDateTo,
        DateTime? createdAtFrom,
        DateTime? createdAtTo,
        CancellationToken cancellationToken);
}