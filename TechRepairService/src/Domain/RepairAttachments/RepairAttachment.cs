using Domain.RepairOrders;

namespace Domain.RepairAttachments;

public class RepairAttachment
{
    public RepairAttachmentId Id { get; }
    public string OriginalName { get; private set; }
    public RepairOrderId RepairOrderId { get; private set; }
    public RepairOrder RepairOrder { get; private set; } = null!;

    private RepairAttachment(RepairAttachmentId id, string originalName, RepairOrderId repairOrderId)
        => (Id, OriginalName, RepairOrderId) = (id, originalName, repairOrderId);

    public static RepairAttachment New(RepairAttachmentId id, string originalName, RepairOrderId repairOrderId)
        => new(id, originalName, repairOrderId);
}