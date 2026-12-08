using Domain.RepairServiceTypes;

namespace Api.Dtos;

public record RepairServiceTypeDto(
    Guid Id,
    string Name,
    DateTime CreatedAt)
{
    public static RepairServiceTypeDto FromDomainModel(RepairServiceType serviceType)
        => new(serviceType.Id.Value, serviceType.Name, serviceType.CreatedAt);
}

public record CreateRepairServiceTypeDto(string Name);