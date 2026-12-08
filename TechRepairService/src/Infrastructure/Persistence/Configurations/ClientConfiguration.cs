using Domain.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new ClientId(x));

        builder.Property(x => x.FullName)
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.HasIndex(x => x.Email)
            .IsUnique();
    }
}