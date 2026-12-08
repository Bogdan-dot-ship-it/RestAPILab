using Domain.RepairAttachments;

namespace Api.Dtos;

public record RepairAttachmentDto(
    Guid Id,
    string OriginalName,
    Guid RepairOrderId)
{
    public static RepairAttachmentDto FromDomainModel(RepairAttachment attachment)
        => new(attachment.Id.Value, attachment.OriginalName, attachment.RepairOrderId.Value);
}