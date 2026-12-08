using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention());

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        services.AddScoped<RepairOrderRepository>();
        services.AddScoped<IRepairOrderRepository>(provider => provider.GetRequiredService<RepairOrderRepository>());
        services.AddScoped<IRepairOrderQueries>(provider => provider.GetRequiredService<RepairOrderRepository>());

        services.AddScoped<RepairServiceTypeRepository>();
        services.AddScoped<IRepairServiceTypeRepository>(provider => provider.GetRequiredService<RepairServiceTypeRepository>());
        services.AddScoped<IRepairServiceTypeQueries>(provider => provider.GetRequiredService<RepairServiceTypeRepository>());

        services.AddScoped<IRepairAttachmentRepository, RepairAttachmentRepository>();
    }
}