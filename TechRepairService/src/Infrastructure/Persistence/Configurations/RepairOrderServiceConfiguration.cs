using Domain.RepairOrders;
using Domain.RepairServiceTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RepairOrderServiceConfiguration : IEntityTypeConfiguration<RepairOrderService>
{
    public void Configure(EntityTypeBuilder<RepairOrderService> builder)
    {
        builder.HasKey(x => new { x.RepairOrderId, x.RepairServiceTypeId });

        builder.Property(x => x.RepairOrderId)
            .HasConversion(x => x.Value, x => new RepairOrderId(x));

        builder.Property(x => x.RepairServiceTypeId)
            .HasConversion(x => x.Value, x => new RepairServiceTypeId(x));

        builder.HasOne(x => x.RepairOrder)
            .WithMany(x => x.Services)
            .HasForeignKey(x => x.RepairOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.RepairServiceType)
            .WithMany(x => x.RepairOrderServices)
            .HasForeignKey(x => x.RepairServiceTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}