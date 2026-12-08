using Domain.RepairAttachments;

namespace Application.Common.Interfaces.Repositories;

public interface IRepairAttachmentRepository
{
    Task<RepairAttachment> Add(RepairAttachment attachment, CancellationToken cancellationToken);
}