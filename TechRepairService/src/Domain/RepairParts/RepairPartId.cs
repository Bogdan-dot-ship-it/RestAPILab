namespace Domain.RepairParts;

public record RepairPartId(Guid Value)
{
    public static RepairPartId New() => new(Guid.NewGuid());
    public static RepairPartId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}