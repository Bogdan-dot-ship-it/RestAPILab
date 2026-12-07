using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.RepairOrders;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RepairOrderRepository(ApplicationDbContext context) : IRepairOrderRepository, IRepairOrderQueries
{
    public async Task<IReadOnlyList<RepairOrder>> GetAll(CancellationToken cancellationToken)
    {
        return await context.RepairOrders
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<RepairOrder>> GetById(RepairOrderId id, CancellationToken cancellationToken)
    {
        var entity = await context.RepairOrders
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<RepairOrder>.None;
    }

    public async Task<Option<RepairOrder>> GetByOrderNumber(string orderNumber, CancellationToken cancellationToken)
    {
        var entity = await context.RepairOrders
            .FirstOrDefaultAsync(x => x.OrderNumber == orderNumber, cancellationToken);

        return entity ?? Option<RepairOrder>.None;
    }

    public async Task<RepairOrder> Add(RepairOrder repairOrder, CancellationToken cancellationToken)
    {
        await context.RepairOrders.AddAsync(repairOrder, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return repairOrder;
    }

    public async Task<RepairOrder> Update(RepairOrder repairOrder, CancellationToken cancellationToken)
    {
        context.RepairOrders.Update(repairOrder);
        await context.SaveChangesAsync(cancellationToken);
        return repairOrder;
    }

    public async Task Delete(RepairOrder repairOrder, CancellationToken cancellationToken)
    {
        context.RepairOrders.Remove(repairOrder);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RepairOrder>> Filter(
    string? ticketNumber,
    string? problemDescription,
    Guid? clientId,
    Guid? deviceId,
    Guid? technicianId,
    RepairStatus? status,
    bool? isWarranty,
    decimal? costFrom,
    decimal? costTo,
    DateTime? acceptedAtFrom,
    DateTime? acceptedAtTo,
    DateTime? createdAtFrom,
    DateTime? createdAtTo,
    CancellationToken cancellationToken)
    {
        IQueryable<RepairOrder> query = _context.RepairOrders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(ticketNumber))
            query = query.Where(x => EF.Functions.ILike(x.TicketNumber, $"%{ticketNumber}%"));

        if (!string.IsNullOrWhiteSpace(problemDescription))
            query = query.Where(x => EF.Functions.ILike(x.ProblemDescription, $"%{problemDescription}%"));

        if (clientId.HasValue)
            query = query.Where(x => x.ClientId == new ClientId(clientId.Value));

        if (deviceId.HasValue)
            query = query.Where(x => x.DeviceId == new DeviceId(deviceId.Value));

        if (technicianId.HasValue)
            query = query.Where(x => x.TechnicianId == new TechnicianId(technicianId.Value));

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (isWarranty.HasValue)
            query = query.Where(x => x.IsWarranty == isWarranty.Value);

        if (costFrom.HasValue)
            query = query.Where(x => x.EstimatedCost >= costFrom.Value);

        if (costTo.HasValue)
            query = query.Where(x => x.EstimatedCost <= costTo.Value);

        if (acceptedAtFrom.HasValue)
            query = query.Where(x => x.AcceptedAt >= acceptedAtFrom.Value);

        if (acceptedAtTo.HasValue)
            query = query.Where(x => x.AcceptedAt <= acceptedAtTo.Value);

        if (createdAtFrom.HasValue)
            query = query.Where(x => x.CreatedAt >= createdAtFrom.Value);

        if (createdAtTo.HasValue)
            query = query.Where(x => x.CreatedAt <= createdAtTo.Value);

        return await query.ToListAsync(cancellationToken);
    }
}