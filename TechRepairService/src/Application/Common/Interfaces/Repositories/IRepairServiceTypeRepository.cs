using Domain.RepairServiceTypes;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IRepairServiceTypeRepository
{
    Task<Option<RepairServiceType>> GetById(RepairServiceTypeId id, CancellationToken cancellationToken);
    Task<Option<RepairServiceType>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<RepairServiceType>> GetByIds(
        IReadOnlyCollection<RepairServiceTypeId> ids,
        CancellationToken cancellationToken);
    Task<RepairServiceType> Add(RepairServiceType serviceType, CancellationToken cancellationToken);
}