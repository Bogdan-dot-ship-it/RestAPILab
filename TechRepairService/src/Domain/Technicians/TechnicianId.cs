namespace Domain.Technicians;

public record TechnicianId(Guid Value)
{
    public static TechnicianId New() => new(Guid.NewGuid());
    public static TechnicianId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}