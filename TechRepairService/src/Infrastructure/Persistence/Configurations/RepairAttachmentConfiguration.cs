using Domain.RepairAttachments;
using Domain.RepairOrders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RepairAttachmentConfiguration : IEntityTypeConfiguration<RepairAttachment>
{
    public void Configure(EntityTypeBuilder<RepairAttachment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new RepairAttachmentId(x));

        builder.Property(x => x.OriginalName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.RepairOrderId)
            .HasConversion(x => x.Value, x => new RepairOrderId(x))
            .IsRequired();

        builder.HasOne(x => x.RepairOrder)
            .WithMany(x => x.Attachments)
            .HasForeignKey(x => x.RepairOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}