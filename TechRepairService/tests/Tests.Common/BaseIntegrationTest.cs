using System.Net.Http.Headers;
using Domain.Clients;
using Domain.Devices;
using Domain.Technicians;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Tests.Data;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebFactory>, IDisposable
{
    private readonly IServiceScope _scope;
    protected readonly ApplicationDbContext Context;
    protected readonly HttpClient Client;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        _scope = factory.Services.CreateScope();
        Context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(TestAuthHandler.AuthenticationScheme);
    }

    protected async Task SeedBaseEntitiesAsync()
    {
        var clientId = Guid.NewGuid();
        var client = Domain.Clients.Client.New(
            clientId,
            "Тестовий Клієнт",
            "+380991112233",
            "test.client@example.com");

        var firstDevice = Device.New(
            RepairOrdersTestData.FirstDeviceId,
            clientId,
            "Apple",
            "iPhone 15 Pro",
            "SN-TEST-0001",
            "Smartphone");

        var secondDevice = Device.New(
            RepairOrdersTestData.SecondDeviceId,
            clientId,
            "Samsung",
            "Galaxy S24",
            "SN-TEST-0002",
            "Smartphone");

        var firstTechnician = Technician.New(
            RepairOrdersTestData.FirstTechnicianId,
            "Олександр Коваль",
            "Laptops & Phones",
            "+380992223344");

        var secondTechnician = Technician.New(
            RepairOrdersTestData.SecondTechnicianId,
            "Дмитро Мельник",
            "Consoles & PC",
            "+380993334455");

        await Context.Clients.AddAsync(client);
        await Context.Devices.AddRangeAsync(firstDevice, secondDevice);
        await Context.Technicians.AddRangeAsync(firstTechnician, secondTechnician);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    protected async Task CleanupDatabaseAsync()
    {
        // Порядок видалення важливий, оскільки у RepairOrder -> Device стоїть DeleteBehavior.Restrict
        Context.RepairOrders.RemoveRange(Context.RepairOrders);
        await Context.SaveChangesAsync();

        Context.Devices.RemoveRange(Context.Devices);
        Context.Technicians.RemoveRange(Context.Technicians);
        Context.Clients.RemoveRange(Context.Clients);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        _scope.Dispose();
        Client.Dispose();
    }
}