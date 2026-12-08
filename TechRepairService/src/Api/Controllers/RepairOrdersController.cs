using Api.Dtos;
using Api.Dtos.RepairOrders;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.RepairOrders.Commands;
using Domain.Devices;
using Domain.RepairOrders;
using Domain.Technicians;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("repair-orders")]
[ApiController]
public class RepairOrdersController(
    ISender sender,
    IRepairOrderQueries repairOrderQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RepairOrderDto>>> GetRepairOrders(CancellationToken cancellationToken)
    {
        var orders = await repairOrderQueries.GetAll(cancellationToken);
        return Ok(orders.Select(RepairOrderDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RepairOrderDto>> GetRepairOrder(Guid id, CancellationToken cancellationToken)
    {
        var order = await repairOrderQueries.GetById(new RepairOrderId(id), cancellationToken);

        return order.Match<ActionResult<RepairOrderDto>>(
            p => Ok(RepairOrderDto.FromDomainModel(p)),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<RepairOrderDto>> CreateRepairOrder(
        [FromBody] CreateRepairOrderDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateRepairOrderCommand
        {
            Title = request.Title,
            Description = request.Description,
            ServiceTypeIds = request.ServiceTypeIds,
            Attributes = request.Attributes?.ToDomainModel(),
            OrderNumber = request.OrderNumber,
            DeviceModel = request.DeviceModel,
            EstimatedCost = request.EstimatedCost,
            IsUrgent = request.IsUrgent,
            Status = request.Status,
            EstimatedCompletionDate = request.EstimatedCompletionDate,
            DeviceId = request.DeviceId,
            TechnicianId = request.TechnicianId
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RepairOrderDto>>(
            p => CreatedAtAction(nameof(GetRepairOrder), new { id = p.Id.Value }, RepairOrderDto.FromDomainModel(p)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<RepairOrderDto>> UpdateRepairOrderBody(
        [FromBody] UpdateRepairOrderDto request,
        CancellationToken cancellationToken)
        => await ExecuteUpdate(request.Id, request, cancellationToken);

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RepairOrderDto>> UpdateRepairOrder(
        Guid id,
        [FromBody] UpdateRepairOrderDto request,
        CancellationToken cancellationToken)
        => await ExecuteUpdate(id, request, cancellationToken);

    private async Task<ActionResult<RepairOrderDto>> ExecuteUpdate(
        Guid id,
        UpdateRepairOrderDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateRepairOrderCommand
        {
            Id = id,
            Title = request.Title,
            Description = request.Description,
            ServiceTypeIds = request.ServiceTypeIds,
            Attributes = request.Attributes?.ToDomainModel(),
            OrderNumber = request.OrderNumber,
            DeviceModel = request.DeviceModel,
            EstimatedCost = request.EstimatedCost,
            IsUrgent = request.IsUrgent,
            Status = request.Status,
            EstimatedCompletionDate = request.EstimatedCompletionDate,
            DeviceId = request.DeviceId,
            TechnicianId = request.TechnicianId
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RepairOrderDto>>(
            p => Ok(RepairOrderDto.FromDomainModel(p)),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRepairOrder(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteRepairOrderCommand { Id = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    public async Task<ActionResult<RepairAttachmentDto>> UploadImage(
        Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["file"] = ["File is required and cannot be empty."]
            }));
        }

        await using var stream = file.OpenReadStream();
        var command = new UploadRepairOrderAttachmentCommand
        {
            RepairOrderId = id,
            OriginalName = file.FileName,
            FileStream = stream
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RepairAttachmentDto>>(
            att => Created($"/repair-orders/{id}/images/{att.Id.Value}", RepairAttachmentDto.FromDomainModel(att)),
            e => e.ToObjectResult());
    }

    [HttpPost("filter")]
    public async Task<ActionResult<IReadOnlyList<RepairOrderDto>>> Filter(
        [FromBody] SearchRepairOrderDto dto,
        CancellationToken cancellationToken)
    {
        var orders = await repairOrderQueries.Filter(
            dto.OrderNumber,
            dto.DeviceModel,
            dto.DeviceId.HasValue ? new DeviceId(dto.DeviceId.Value) : null,
            dto.TechnicianId.HasValue ? new TechnicianId(dto.TechnicianId.Value) : null,
            dto.CostFrom,
            dto.CostTo,
            dto.IsUrgent,
            dto.Status,
            dto.CompletionDateFrom,
            dto.CompletionDateTo,
            dto.CreatedAtFrom,
            dto.CreatedAtTo,
            cancellationToken);

        return Ok(orders.Select(RepairOrderDto.FromDomainModel).ToList());
    }
}