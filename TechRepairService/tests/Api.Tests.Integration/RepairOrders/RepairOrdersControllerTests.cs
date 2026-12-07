using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.RepairOrders;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.RepairOrders;

public class RepairOrdersControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/repair-orders";

    private readonly RepairOrder _firstOrder = RepairOrdersTestData.FirstOrder();
    private readonly RepairOrder _secondOrder = RepairOrdersTestData.SecondOrder();

    public RepairOrdersControllerTests(IntegrationTestWebFactory factory) : base(factory) { }

    public async Task InitializeAsync()
    {
        await SeedBaseEntitiesAsync();

        await Context.RepairOrders.AddRangeAsync(_firstOrder, _secondOrder);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await CleanupDatabaseAsync();
    }

    // ==================== GET ====================

    [Fact]
    public async Task ShouldGetAllRepairOrders()
    {
        // Arrange
        var expectedIds = new[] { _firstOrder.Id.Value, _secondOrder.Id.Value };

        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        result!.Select(x => x.Id).Should().BeEquivalentTo(expectedIds);
    }

    [Fact]
    public async Task ShouldGetRepairOrderById()
    {
        // Arrange
        var targetId = _firstOrder.Id.Value;

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{targetId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<RepairOrderDto>();
        dto.Should().NotBeNull();
        dto!.OrderNumber.Should().Be(_firstOrder.OrderNumber);
        dto.DeviceModel.Should().Be(_firstOrder.DeviceModel);
        dto.EstimatedCost.Should().Be(_firstOrder.EstimatedCost);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenGettingNonExistentOrder()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ==================== POST ====================

    [Fact]
    public async Task ShouldCreateRepairOrder_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            "ORD-9999",
            "Lenovo ThinkPad X1 Carbon",
            5400.00m,
            true,
            RepairStatus.Received,
            new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc),
            RepairOrdersTestData.FirstDeviceId,
            RepairOrdersTestData.FirstTechnicianId);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<RepairOrderDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().NotBeEmpty();

        var dbOrder = await Context.RepairOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new RepairOrderId(dto.Id));

        dbOrder.Should().NotBeNull();
        dbOrder!.OrderNumber.Should().Be(request.OrderNumber);
        dbOrder.DeviceModel.Should().Be(request.DeviceModel);
        dbOrder.EstimatedCost.Should().Be(request.EstimatedCost);
        dbOrder.IsUrgent.Should().BeTrue();
    }

    [Fact]
    public async Task ShouldNotCreateRepairOrder_WhenOrderNumberAlreadyExists()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            _firstOrder.OrderNumber, // дублікат унікального номера замовлення
            "Sony PlayStation 5",
            3100.00m,
            false,
            RepairStatus.Received,
            new DateTime(2026, 6, 5, 10, 0, 0, DateTimeKind.Utc));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var count = await Context.RepairOrders.AsNoTracking().CountAsync();
        count.Should().Be(2);
    }

    [Fact]
    public async Task ShouldNotCreateRepairOrder_WhenDataIsInvalid()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            "",     // порожній OrderNumber
            "",     // порожня DeviceModel
            -500m,  // від'ємна вартість ремонту
            false,
            RepairStatus.Received,
            DateTime.UtcNow);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var count = await Context.RepairOrders.AsNoTracking().CountAsync();
        count.Should().Be(2);
    }

    // ==================== PUT ====================

    [Fact]
    public async Task ShouldUpdateRepairOrder_WhenKeepingOwnOrderNumber()
    {
        // Arrange
        var newCompletionDate = new DateTime(2026, 7, 1, 15, 0, 0, DateTimeKind.Utc);
        var request = new UpdateRepairOrderDto(
            _firstOrder.OrderNumber, // залишаємо власний номер — не має бути 409 Conflict
            "Apple iPhone 15 Pro Max",
            3900.00m,
            false,
            RepairStatus.Completed,
            newCompletionDate,
            RepairOrdersTestData.SecondDeviceId,
            RepairOrdersTestData.SecondTechnicianId);

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstOrder.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dbOrder = await Context.RepairOrders
            .AsNoTracking()
            .FirstAsync(x => x.Id == _firstOrder.Id);

        dbOrder.DeviceModel.Should().Be("Apple iPhone 15 Pro Max");
        dbOrder.EstimatedCost.Should().Be(3900.00m);
        dbOrder.IsUrgent.Should().BeFalse();
        dbOrder.Status.Should().Be(RepairStatus.Completed);
        dbOrder.EstimatedCompletionDate.Should().Be(newCompletionDate);
    }

    [Fact]
    public async Task ShouldNotUpdateRepairOrder_WhenOrderNumberBelongsToAnotherOrder()
    {
        // Arrange
        var request = new UpdateRepairOrderDto(
            _secondOrder.OrderNumber, // номер іншого існуючого замовлення
            "Updated Model",
            2500.00m,
            true,
            RepairStatus.InProgress,
            _firstOrder.EstimatedCompletionDate);

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstOrder.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var dbOrder = await Context.RepairOrders.AsNoTracking().FirstAsync(x => x.Id == _firstOrder.Id);
        dbOrder.OrderNumber.Should().Be(_firstOrder.OrderNumber);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingNonExistentOrder()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateRepairOrderDto(
            "ORD-7777",
            "Dell XPS 15",
            4500.00m,
            false,
            RepairStatus.Received,
            DateTime.UtcNow.AddDays(3));

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{nonExistentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotUpdateRepairOrder_WhenDataIsInvalid()
    {
        // Arrange
        var request = new UpdateRepairOrderDto(
            "",
            "",
            -100m,
            false,
            RepairStatus.Received,
            _firstOrder.EstimatedCompletionDate);

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstOrder.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ==================== DELETE ====================

    [Fact]
    public async Task ShouldDeleteRepairOrder_WhenOrderExists()
    {
        // Arrange
        var targetId = _firstOrder.Id.Value;

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{targetId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var dbOrder = await Context.RepairOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _firstOrder.Id);
        dbOrder.Should().BeNull();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingNonExistentOrder()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
