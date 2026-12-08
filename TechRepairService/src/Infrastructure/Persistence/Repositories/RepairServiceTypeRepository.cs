using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.RepairServiceTypes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RepairServiceTypeRepository(ApplicationDbContext context)
    : IRepairServiceTypeRepository, IRepairServiceTypeQueries
{
    public async Task<IReadOnlyList<RepairServiceType>> GetAll(CancellationToken cancellationToken)
        => await context.RepairServiceTypes.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Option<RepairServiceType>> GetById(
        RepairServiceTypeId id,
        CancellationToken cancellationToken)
    {
        var entity = await context.RepairServiceTypes
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<RepairServiceType>.None;
    }

    public async Task<Option<RepairServiceType>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.RepairServiceTypes
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

        return entity ?? Option<RepairServiceType>.None;
    }

    public async Task<IReadOnlyList<RepairServiceType>> GetByIds(
        IReadOnlyCollection<RepairServiceTypeId> ids,
        CancellationToken cancellationToken)
        => await context.RepairServiceTypes
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);

    public async Task<RepairServiceType> Add(RepairServiceType serviceType, CancellationToken cancellationToken)
    {
        await context.RepairServiceTypes.AddAsync(serviceType, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return serviceType;
    }
}