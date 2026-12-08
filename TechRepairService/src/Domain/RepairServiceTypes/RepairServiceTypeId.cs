namespace Domain.RepairServiceTypes;

public record RepairServiceTypeId(Guid Value)
{
    public static RepairServiceTypeId New() => new(Guid.NewGuid());
    public static RepairServiceTypeId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}