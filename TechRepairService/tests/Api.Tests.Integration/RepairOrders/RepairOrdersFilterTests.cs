using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Api.Dtos.RepairOrders;
using Domain.RepairOrders;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.RepairOrders;

public class RepairOrdersFilterTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string FilterRoute = "/repair-orders/filter";

    private RepairOrder _first = null!;
    private RepairOrder _second = null!;
    private RepairOrder _third = null!;
    private RepairOrder _fourth = null!;

    public RepairOrdersFilterTests(IntegrationTestWebFactory factory) : base(factory) { }

    public async Task InitializeAsync()
    {
        await SeedBaseEntitiesAsync();

        _first = RepairOrdersTestData.FirstOrder();
        await Task.Delay(50);
        _second = RepairOrdersTestData.SecondOrder();
        await Task.Delay(50);
        _third = RepairOrdersTestData.ThirdOrder();
        await Task.Delay(50);
        _fourth = RepairOrdersTestData.FourthOrder();

        await Context.RepairOrders.AddRangeAsync(_first, _second, _third, _fourth);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await CleanupDatabaseAsync();
    }

    [Fact]
    public async Task Filter_WithEmptyParameters_ShouldReturnAllOrders()
    {
        // Arrange
        var request = new SearchRepairOrderDto();

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(
            new[] { _first.Id.Value, _second.Id.Value, _third.Id.Value, _fourth.Id.Value });
    }

    [Fact]
    public async Task Filter_ByOrderNumber_CaseInsensitive_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(OrderNumber: "ord-200");

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _second.Id.Value });
    }

    [Fact]
    public async Task Filter_ByDeviceModel_CaseInsensitive_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(DeviceModel: "apple");

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _first.Id.Value, _third.Id.Value });
    }

    [Fact]
    public async Task Filter_ByDeviceId_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(DeviceId: RepairOrdersTestData.FirstDeviceId);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _first.Id.Value, _third.Id.Value });
    }

    [Fact]
    public async Task Filter_ByTechnicianId_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(TechnicianId: RepairOrdersTestData.SecondTechnicianId);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _second.Id.Value, _third.Id.Value });
    }

    [Fact]
    public async Task Filter_ByCostRange_Inclusive_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(CostFrom: 2500.00m, CostTo: 4200.00m);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _first.Id.Value, _third.Id.Value });
    }

    [Fact]
    public async Task Filter_ByIsUrgent_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(IsUrgent: true);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _first.Id.Value, _fourth.Id.Value });
    }

    [Fact]
    public async Task Filter_ByStatus_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(Status: RepairStatus.Completed);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _third.Id.Value });
    }

    [Fact]
    public async Task Filter_ByCompletionDateRange_Inclusive_ShouldReturnMatching()
    {
        // Arrange
        var request = new SearchRepairOrderDto(
            CompletionDateFrom: new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            CompletionDateTo: new DateTime(2026, 4, 30, 23, 59, 59, DateTimeKind.Utc));

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _second.Id.Value, _third.Id.Value });
    }

    [Fact]
    public async Task Filter_ByCreatedAtTo_ShouldReturnMatching()
    {
        // Arrange
        var secondFromDb = await Context.RepairOrders.AsNoTracking().FirstAsync(x => x.Id == _second.Id);
        var request = new SearchRepairOrderDto(CreatedAtTo: secondFromDb.CreatedAt);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _first.Id.Value, _second.Id.Value });
    }

    [Fact]
    public async Task Filter_ByCombinedParameters_ShouldApplyLogicalAnd()
    {
        // Arrange
        var request = new SearchRepairOrderDto(
            DeviceModel: "Apple",
            IsUrgent: true,
            Status: RepairStatus.Received,
            CostFrom: 1000m);

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _first.Id.Value });
    }

    [Fact]
    public async Task Filter_WithNoMatches_ShouldReturnEmptyList()
    {
        // Arrange
        var request = new SearchRepairOrderDto(OrderNumber: "NON-EXISTENT-999");

        // Act
        var response = await Client.PostAsJsonAsync(FilterRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}
