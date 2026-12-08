using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.RepairServiceTypes.Commands;
using Domain.RepairServiceTypes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("repair-service-types")]
[ApiController]
public class RepairServiceTypesController(
    ISender sender,
    IRepairServiceTypeQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RepairServiceTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await queries.GetAll(cancellationToken);
        return Ok(items.Select(RepairServiceTypeDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RepairServiceTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await queries.GetById(new RepairServiceTypeId(id), cancellationToken);

        return item.Match<ActionResult<RepairServiceTypeDto>>(
            st => Ok(RepairServiceTypeDto.FromDomainModel(st)),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<RepairServiceTypeDto>> Create(
        [FromBody] CreateRepairServiceTypeDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateRepairServiceTypeCommand { Name = request.Name };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RepairServiceTypeDto>>(
            st => CreatedAtAction(nameof(GetById), new { id = st.Id.Value }, RepairServiceTypeDto.FromDomainModel(st)),
            e => e.ToObjectResult());
    }
}