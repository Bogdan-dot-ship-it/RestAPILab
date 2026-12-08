using Domain.Technicians;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TechnicianConfiguration : IEntityTypeConfiguration<Technician>
{
    public void Configure(EntityTypeBuilder<Technician> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new TechnicianId(x));

        builder.Property(x => x.FullName)
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.Property(x => x.Specialization)
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnType("boolean")
            .IsRequired();
    }
}