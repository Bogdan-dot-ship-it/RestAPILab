namespace Domain.RepairAttachments;

public record RepairAttachmentId(Guid Value)
{
    public static RepairAttachmentId New() => new(Guid.NewGuid());
    public static RepairAttachmentId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}