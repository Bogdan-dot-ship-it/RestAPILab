using Application.Common.Interfaces.Repositories;
using Domain.RepairAttachments;

namespace Infrastructure.Persistence.Repositories;

public class RepairAttachmentRepository(ApplicationDbContext context) : IRepairAttachmentRepository
{
    public async Task<RepairAttachment> Add(RepairAttachment attachment, CancellationToken cancellationToken)
    {
        await context.RepairAttachments.AddAsync(attachment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return attachment;
    }
}