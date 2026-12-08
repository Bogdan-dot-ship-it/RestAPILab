namespace Domain.Clients;

public record ClientId(Guid Value)
{
    public static ClientId New() => new(Guid.NewGuid());
    public static ClientId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}