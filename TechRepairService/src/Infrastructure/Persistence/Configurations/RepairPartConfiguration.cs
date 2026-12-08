using Domain.RepairOrders;
using Domain.RepairParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RepairPartConfiguration : IEntityTypeConfiguration<RepairPart>
{
    public void Configure(EntityTypeBuilder<RepairPart> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new RepairPartId(x));

        builder.Property(x => x.RepairOrderId)
            .HasConversion(x => x.Value, x => new RepairOrderId(x))
            .IsRequired();

        builder.HasOne<RepairOrder>()
            .WithMany()
            .HasForeignKey(x => x.RepairOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.Name)
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.Property(x => x.PartNumber)
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnType("integer")
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .HasColumnType("numeric(10,2)")
            .IsRequired();
    }
}