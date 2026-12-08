using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.RepairOrders;
using Domain.RepairServiceTypes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.RepairOrders;

public class RepairOrdersControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory)
{
    private readonly RepairServiceType _diagnosticsGroup = RepairServiceTypesTestData.DiagnosticsServiceType();
    private readonly RepairServiceType _screenGroup = RepairServiceTypesTestData.ScreenReplacementServiceType();
    private readonly RepairServiceType _batteryGroup = RepairServiceTypesTestData.BatteryReplacementServiceType();
    private readonly RepairOrder _firstOrder = RepairOrdersTestData.FirstTestRepairOrder();

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        await Context.RepairServiceTypes.AddRangeAsync(_diagnosticsGroup, _screenGroup, _batteryGroup);
        _firstOrder.SyncServices([_diagnosticsGroup.Id]);
        await Context.RepairOrders.AddAsync(_firstOrder);
        await Context.SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldListRepairOrdersWithAssignedGroups()
    {
        // Act
        var response = await Client.GetAsync("/repair-orders");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<RepairOrderDto>>();
        items.Should().NotBeNull();
        items!.Should().ContainSingle(x => x.Id == _firstOrder.Id.Value);
        items.First().ServiceTypes.Should().ContainSingle(g => g.Id == _diagnosticsGroup.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateRepairOrderWithGroupsAndAttributes()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            Title: "iPad Pro Charging Port Repair",
            Description: "USB-C connector replacement and power IC check.",
            ServiceTypeIds: [_diagnosticsGroup.Id.Value, _batteryGroup.Id.Value],
            OrderNumber: "ORD-2026-NEW",
            DeviceModel: "iPad Pro 12.9",
            EstimatedCost: 5400.00m,
            IsUrgent: true,
            Status: RepairStatus.Received,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(4),
            Attributes: new RepairDiagnosticsDto(82, true, "Liquid indicator triggered", "SN-IPAD-999"),
            DeviceId: RepairOrdersTestData.FirstDeviceId.Value,
            TechnicianId: RepairOrdersTestData.FirstTechnicianId.Value);

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<RepairOrderDto>();
        created.Should().NotBeNull();

        var dbOrder = await Context.RepairOrders
            .AsNoTracking()
            .Include(x => x.Services)
            .FirstOrDefaultAsync(x => x.Id == new RepairOrderId(created!.Id));

        dbOrder.Should().NotBeNull();
        dbOrder!.Title.Should().Be("iPad Pro Charging Port Repair");
        dbOrder.Services.Should().HaveCount(2);
        dbOrder.Attributes.BatteryHealthPercent.Should().Be(82);
        dbOrder.Attributes.HasWaterDamage.Should().BeTrue();
        EmailService.SentEmails.Should().ContainSingle();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenCreatingRepairOrderWithUnknownGroupId()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            Title: "Order With Unknown Group",
            Description: "Valid description for order creation test.",
            ServiceTypeIds: [Guid.NewGuid()],
            OrderNumber: "ORD-2026-404",
            DeviceModel: "Pixel 9",
            EstimatedCost: 3000m,
            IsUrgent: false,
            Status: RepairStatus.Received,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(2));

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenCreatingRepairOrderWithDuplicateTitle()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            Title: _firstOrder.Title,
            Description: "Duplicate title test description.",
            ServiceTypeIds: [_diagnosticsGroup.Id.Value],
            OrderNumber: "ORD-2026-DUP",
            DeviceModel: "iPhone 15",
            EstimatedCost: 2000m,
            IsUrgent: false,
            Status: RepairStatus.Received,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(2));

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenCreateRepairOrderInputIsInvalid()
    {
        // Arrange
        var request = new CreateRepairOrderDto(
            Title: "ab",
            Description: "x",
            ServiceTypeIds: [],
            OrderNumber: "",
            DeviceModel: "",
            EstimatedCost: -10m,
            IsUrgent: false,
            Status: RepairStatus.Received,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(1));

        // Act
        var response = await Client.PostAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateRepairOrderAndResyncGroups()
    {
        // Arrange (initially linked to _diagnosticsGroup; re-sync to _screenGroup & _batteryGroup)
        var request = new UpdateRepairOrderDto(
            Id: _firstOrder.Id.Value,
            Title: "Updated iPhone 15 Pro Full Service",
            Description: "Updated description after full technician inspection.",
            ServiceTypeIds: [_screenGroup.Id.Value, _batteryGroup.Id.Value],
            OrderNumber: _firstOrder.OrderNumber,
            DeviceModel: "iPhone 15 Pro Max",
            EstimatedCost: 14900m,
            IsUrgent: false,
            Status: RepairStatus.InProgress,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(5),
            Attributes: new RepairDiagnosticsDto(78, false, "Updated notes", "SN-UPD-01"));

        // Act
        var response = await Client.PutAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        Context.ChangeTracker.Clear();
        var updated = await Context.RepairOrders
            .AsNoTracking()
            .Include(x => x.Services)
            .FirstAsync(x => x.Id == _firstOrder.Id);

        updated.Title.Should().Be("Updated iPhone 15 Pro Full Service");
        updated.UpdatedAt.Should().NotBeNull();
        updated.Services.Select(x => x.RepairServiceTypeId)
            .Should().BeEquivalentTo([_screenGroup.Id, _batteryGroup.Id]);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingRepairOrderWithUnknownGroupId()
    {
        // Arrange
        var request = new UpdateRepairOrderDto(
            Id: _firstOrder.Id.Value,
            Title: "Valid Updated Title",
            Description: "Valid updated description text.",
            ServiceTypeIds: [Guid.NewGuid()],
            OrderNumber: _firstOrder.OrderNumber,
            DeviceModel: _firstOrder.DeviceModel,
            EstimatedCost: 5000m,
            IsUrgent: false,
            Status: RepairStatus.InProgress,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(3));

        // Act
        var response = await Client.PutAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingUnknownRepairOrder()
    {
        // Arrange
        var unknownId = Guid.NewGuid();
        var request = new UpdateRepairOrderDto(
            Id: unknownId,
            Title: "Non-existing Order Title",
            Description: "Valid description for non-existing order.",
            ServiceTypeIds: [_diagnosticsGroup.Id.Value],
            OrderNumber: "ORD-UNKNOWN",
            DeviceModel: "Dell XPS 15",
            EstimatedCost: 3500m,
            IsUrgent: false,
            Status: RepairStatus.Received,
            EstimatedCompletionDate: DateTime.UtcNow.AddDays(2));

        // Act
        var response = await Client.PutAsJsonAsync("/repair-orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteRepairOrderAndCascadeLinksAndAttachments()
    {
        // Act
        var response = await Client.DeleteAsync($"/repair-orders/{_firstOrder.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        (await Context.RepairOrders.AnyAsync(x => x.Id == _firstOrder.Id)).Should().BeFalse();
        (await Context.RepairOrderServices.AnyAsync(x => x.RepairOrderId == _firstOrder.Id)).Should().BeFalse();
        (await Context.RepairAttachments.AnyAsync(x => x.RepairOrderId == _firstOrder.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownRepairOrder()
    {
        // Act
        var response = await Client.DeleteAsync($"/repair-orders/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUploadAttachmentToExistingRepairOrder()
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        var fileBytes = "fake-image-binary-content"u8.ToArray();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", "damaged_screen.png");

        // Act
        var response = await Client.PostAsync($"/repair-orders/{_firstOrder.Id.Value}/images", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var attachmentDto = await response.Content.ReadFromJsonAsync<RepairAttachmentDto>();
        attachmentDto.Should().NotBeNull();
        attachmentDto!.OriginalName.Should().Be("damaged_screen.png");

        var dbAttachment = await Context.RepairAttachments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.RepairOrderId == _firstOrder.Id);
        dbAttachment.Should().NotBeNull();
        dbAttachment!.OriginalName.Should().Be("damaged_screen.png");
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUploadingAttachmentToUnknownRepairOrder()
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent("fake-bytes"u8.ToArray());
        form.Add(fileContent, "file", "photo.jpg");

        // Act
        var response = await Client.PostAsync($"/repair-orders/{Guid.NewGuid()}/images", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}