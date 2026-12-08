using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.RepairServiceTypes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.RepairServiceTypes;

public class RepairServiceTypesControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory)
{
    private readonly RepairServiceType _existingServiceType = RepairServiceTypesTestData.DiagnosticsServiceType();

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await Context.RepairServiceTypes.AddAsync(_existingServiceType);
        await Context.SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldCreateServiceType()
    {
        // Arrange
        var request = new CreateRepairServiceTypeDto("Ultrasonic Cleaning");

        // Act
        var response = await Client.PostAsJsonAsync("/repair-service-types", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<RepairServiceTypeDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Ultrasonic Cleaning");

        var dbEntity = await Context.RepairServiceTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new RepairServiceTypeId(created.Id));
        dbEntity.Should().NotBeNull();
        dbEntity!.Name.Should().Be("Ultrasonic Cleaning");
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenServiceTypeNameAlreadyExists()
    {
        // Arrange
        var request = new CreateRepairServiceTypeDto(_existingServiceType.Name);

        // Act
        var response = await Client.PostAsJsonAsync("/repair-service-types", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenCreateServiceTypeInputIsInvalid()
    {
        // Arrange
        var request = new CreateRepairServiceTypeDto(string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync("/repair-service-types", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldGetExistingServiceTypeById()
    {
        // Act
        var response = await Client.GetAsync($"/repair-service-types/{_existingServiceType.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<RepairServiceTypeDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_existingServiceType.Id.Value);
        dto.Name.Should().Be(_existingServiceType.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenServiceTypeDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"/repair-service-types/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}