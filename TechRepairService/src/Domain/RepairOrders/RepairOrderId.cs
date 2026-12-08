namespace Domain.RepairOrders;

public record RepairOrderId(Guid Value)
{
    public static RepairOrderId New() => new(Guid.NewGuid());
    public static RepairOrderId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}