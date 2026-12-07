using Application.Common.Interfaces.Repositories;
using Domain.RepairOrders;
using MediatR;

namespace Application.RepairOrders.Queries;

public record FilterRepairOrdersQuery(
    string? TicketNumber,
    string? ProblemDescription,
    Guid? ClientId,
    Guid? DeviceId,
    Guid? TechnicianId,
    RepairStatus? Status,
    bool? IsWarranty,
    decimal? CostFrom,
    decimal? CostTo,
    DateTime? AcceptedAtFrom,
    DateTime? AcceptedAtTo,
    DateTime? CreatedAtFrom,
    DateTime? CreatedAtTo) : IRequest<IReadOnlyList<RepairOrder>>;

public class FilterRepairOrdersQueryHandler(IRepairOrderRepository repository)
    : IRequestHandler<FilterRepairOrdersQuery, IReadOnlyList<RepairOrder>>
{
    public async Task<IReadOnlyList<RepairOrder>> Handle(
        FilterRepairOrdersQuery request,
        CancellationToken cancellationToken)
    {
        return await repository.Filter(
            request.TicketNumber,
            request.ProblemDescription,
            request.ClientId,
            request.DeviceId,
            request.TechnicianId,
            request.Status,
            request.IsWarranty,
            request.CostFrom,
            request.CostTo,
            request.AcceptedAtFrom,
            request.AcceptedAtTo,
            request.CreatedAtFrom,
            request.CreatedAtTo,
            cancellationToken);
    }
}