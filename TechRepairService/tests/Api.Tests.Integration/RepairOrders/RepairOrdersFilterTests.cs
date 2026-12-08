using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Api.Dtos.RepairOrders;
using Domain.RepairOrders;
using FluentAssertions;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.RepairOrders;

public class RepairOrdersFilterTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory)
{
    private readonly RepairOrder _firstOrder = RepairOrdersTestData.FirstTestRepairOrder();
    private readonly RepairOrder _secondOrder = RepairOrdersTestData.SecondTestRepairOrder();
    private readonly RepairOrder _thirdOrder = RepairOrdersTestData.ExtraTestRepairOrder(
        orderNumber: "ORD-2026-003",
        title: "Samsung Galaxy S24 Battery & Port Check",
        deviceId: RepairOrdersTestData.FirstDeviceId,
        technicianId: RepairOrdersTestData.SecondTechnicianId);

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        await Context.RepairOrders.AddRangeAsync(_firstOrder, _secondOrder, _thirdOrder);
        await Context.SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldReturnAllOrders_WhenFilterIsEmpty()
    {
        // Arrange
        var filter = new SearchRepairOrderDto();

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().NotBeNull();
        items!.Should().HaveCount(3);
    }

    [Fact]
    public async Task ShouldFilterByOrderNumber()
    {
        // Arrange
        var filter = new SearchRepairOrderDto(OrderNumber: "2026-002");

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().ContainSingle();
        items![0].Id.Should().Be(_secondOrder.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterByDeviceModel()
    {
        // Arrange
        var filter = new SearchRepairOrderDto(DeviceModel: "MacBook");

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().ContainSingle();
        items![0].Id.Should().Be(_secondOrder.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterByDeviceIdAndTechnicianId()
    {
        // Arrange
        var filter = new SearchRepairOrderDto(
            DeviceId: RepairOrdersTestData.FirstDeviceId.Value,
            TechnicianId: RepairOrdersTestData.SecondTechnicianId.Value);

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().ContainSingle();
        items![0].Id.Should().Be(_thirdOrder.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterByCostRange()
    {
        // Arrange
        var filter = new SearchRepairOrderDto(CostFrom: 3000m, CostTo: 10000m);

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().ContainSingle();
        items![0].Id.Should().Be(_thirdOrder.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterByIsUrgentAndStatus()
    {
        // Arrange
        var filter = new SearchRepairOrderDto(
            IsUrgent: true,
            Status: RepairStatus.Received);

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().ContainSingle();
        items![0].Id.Should().Be(_firstOrder.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterByCompletionDateRange()
    {
        // Arrange
        var filter = new SearchRepairOrderDto(
            CompletionDateFrom: DateTime.UtcNow.AddDays(4),
            CompletionDateTo: DateTime.UtcNow.AddDays(6));

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders/filter", filter);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().ContainSingle();
        items![0].Id.Should().Be(_secondOrder.Id.Value);
    }
}