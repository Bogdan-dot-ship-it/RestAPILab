using Domain.RepairServiceTypes;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IRepairServiceTypeQueries
{
    Task<IReadOnlyList<RepairServiceType>> GetAll(CancellationToken cancellationToken);
    Task<Option<RepairServiceType>> GetById(RepairServiceTypeId id, CancellationToken cancellationToken);
}