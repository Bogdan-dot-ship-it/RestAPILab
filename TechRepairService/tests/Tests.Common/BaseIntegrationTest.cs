using Domain.Clients;
using Domain.Devices;
using Domain.Technicians;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.TestDoubles;
using Tests.Data;
using Xunit;

namespace Tests.Common;

[Collection("IntegrationTests")]
public abstract class BaseIntegrationTest : IAsyncLifetime
{
    private readonly IServiceScope _scope;
    protected readonly HttpClient Client;
    protected readonly ApplicationDbContext Context;
    protected readonly InMemoryEmailSendingService EmailService;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        _scope = factory.Services.CreateScope();
        Client = factory.CreateClient();
        Context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        EmailService = factory.EmailService;
    }

    public virtual async Task InitializeAsync()
    {
        EmailService.Clear();

        var client = Domain.Clients.Client.New(
            RepairOrdersTestData.DefaultClientId,
            "Test Client",
            "+380991112233",
            "client@test.local");

        var firstDevice = Device.New(
            RepairOrdersTestData.FirstDeviceId,
            RepairOrdersTestData.DefaultClientId,
            "Apple",
            "iPhone 15 Pro",
            "SN-DEV-001",
            "Smartphone");

        var secondDevice = Device.New(
            RepairOrdersTestData.SecondDeviceId,
            RepairOrdersTestData.DefaultClientId,
            "Apple",
            "MacBook Air M2",
            "SN-DEV-002",
            "Laptop");

        var firstTech = Technician.New(
            RepairOrdersTestData.FirstTechnicianId,
            "Ivan Master",
            "Microsoldering",
            "+380992223344");

        var secondTech = Technician.New(
            RepairOrdersTestData.SecondTechnicianId,
            "Petro Fix",
            "Laptops",
            "+380993334455");

        await Context.Clients.AddAsync(client);
        await Context.Devices.AddRangeAsync(firstDevice, secondDevice);
        await Context.Technicians.AddRangeAsync(firstTech, secondTech);
        await Context.SaveChangesAsync();
    }

    public virtual async Task DisposeAsync()
    {
        Context.ChangeTracker.Clear();

        Context.RepairAttachments.RemoveRange(Context.RepairAttachments);
        Context.RepairOrderServices.RemoveRange(Context.RepairOrderServices);
        Context.RepairParts.RemoveRange(Context.RepairParts);
        Context.RepairOrders.RemoveRange(Context.RepairOrders);
        Context.RepairServiceTypes.RemoveRange(Context.RepairServiceTypes);
        Context.Devices.RemoveRange(Context.Devices);
        Context.Technicians.RemoveRange(Context.Technicians);
        Context.Clients.RemoveRange(Context.Clients);

        await Context.SaveChangesAsync();
        _scope.Dispose();
    }
}