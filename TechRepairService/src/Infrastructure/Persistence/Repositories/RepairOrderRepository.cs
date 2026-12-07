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
        string? orderNumber,
        string? deviceModel,
        Guid? deviceId,
        Guid? technicianId,
        decimal? costFrom,
        decimal? costTo,
        bool? isUrgent,
        RepairStatus? status,
        DateTime? completionDateFrom,
        DateTime? completionDateTo,
        DateTime? createdAtFrom,
        DateTime? createdAtTo,
        CancellationToken cancellationToken)
    {
        IQueryable<RepairOrder> query = context.RepairOrders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(orderNumber))
            query = query.Where(x => EF.Functions.ILike(x.OrderNumber, $"%{orderNumber}%"));

        if (!string.IsNullOrWhiteSpace(deviceModel))
            query = query.Where(x => EF.Functions.ILike(x.DeviceModel, $"%{deviceModel}%"));

        if (deviceId.HasValue)
            query = query.Where(x => x.DeviceId == deviceId.Value);

        if (technicianId.HasValue)
            query = query.Where(x => x.TechnicianId == technicianId.Value);

        if (costFrom.HasValue)
            query = query.Where(x => x.EstimatedCost >= costFrom.Value);

        if (costTo.HasValue)
            query = query.Where(x => x.EstimatedCost <= costTo.Value);

        if (isUrgent.HasValue)
            query = query.Where(x => x.IsUrgent == isUrgent.Value);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (completionDateFrom.HasValue)
            query = query.Where(x => x.EstimatedCompletionDate >= completionDateFrom.Value);

        if (completionDateTo.HasValue)
            query = query.Where(x => x.EstimatedCompletionDate <= completionDateTo.Value);

        if (createdAtFrom.HasValue)
            query = query.Where(x => x.CreatedAt >= createdAtFrom.Value);

        if (createdAtTo.HasValue)
            query = query.Where(x => x.CreatedAt <= createdAtTo.Value);

        return await query.ToListAsync(cancellationToken);
    }
}