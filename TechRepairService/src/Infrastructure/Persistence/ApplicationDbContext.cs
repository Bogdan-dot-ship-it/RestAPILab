using Domain.Clients;
using Domain.Devices;
using Domain.RepairAttachments;
using Domain.RepairOrders;
using Domain.RepairParts;
using Domain.RepairServiceTypes;
using Domain.Technicians;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<RepairPart> RepairParts => Set<RepairPart>();

    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<RepairServiceType> RepairServiceTypes => Set<RepairServiceType>();
    public DbSet<RepairOrderService> RepairOrderServices => Set<RepairOrderService>();
    public DbSet<RepairAttachment> RepairAttachments => Set<RepairAttachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}