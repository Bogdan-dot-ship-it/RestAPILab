using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.RepairOrders.Exceptions;
using Domain.Devices;
using Domain.RepairOrders;
using Domain.RepairServiceTypes;
using Domain.Technicians;
using LanguageExt;
using MediatR;

namespace Application.RepairOrders.Commands;

public record CreateRepairOrderCommand : IRequest<Either<RepairOrderException, RepairOrder>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyCollection<Guid> ServiceTypeIds { get; init; }
    public RepairDiagnostics? Attributes { get; init; }

    public required string OrderNumber { get; init; }
    public required string DeviceModel { get; init; }
    public required decimal EstimatedCost { get; init; }
    public required bool IsUrgent { get; init; }
    public required RepairStatus Status { get; init; }
    public required DateTime EstimatedCompletionDate { get; init; }
    public Guid? DeviceId { get; init; }
    public Guid? TechnicianId { get; init; }
}

public class CreateRepairOrderCommandHandler(
    IRepairOrderRepository repairOrderRepository,
    IRepairServiceTypeRepository serviceTypeRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateRepairOrderCommand, Either<RepairOrderException, RepairOrder>>
{
    public async Task<Either<RepairOrderException, RepairOrder>> Handle(
        CreateRepairOrderCommand request,
        CancellationToken cancellationToken)
    {
        var existingByTitle = await repairOrderRepository.GetByTitle(request.Title, cancellationToken);
        if (existingByTitle.IsSome)
        {
            return existingByTitle.Match<Either<RepairOrderException, RepairOrder>>(
                o => new RepairOrderAlreadyExistsException(o.Id),
                () => throw new InvalidOperationException());
        }

        var existingByNumber = await repairOrderRepository.GetByOrderNumber(request.OrderNumber, cancellationToken);
        if (existingByNumber.IsSome)
        {
            return existingByNumber.Match<Either<RepairOrderException, RepairOrder>>(
                o => new RepairOrderAlreadyExistsException(o.Id),
                () => throw new InvalidOperationException());
        }

        var requestedGroupIds = request.ServiceTypeIds
            .Select(id => new RepairServiceTypeId(id))
            .Distinct()
            .ToList();

        var foundGroups = await serviceTypeRepository.GetByIds(requestedGroupIds, cancellationToken);
        var foundIds = foundGroups.Select(g => g.Id).ToHashSet();
        var missingIds = requestedGroupIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return new RepairOrderGroupsNotFoundException(RepairOrderId.Empty(), missingIds);
        }

        return await CreateEntity(request, requestedGroupIds, cancellationToken);
    }

    private async Task<Either<RepairOrderException, RepairOrder>> CreateEntity(
        CreateRepairOrderCommand request,
        IReadOnlyCollection<RepairServiceTypeId> serviceTypeIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = RepairOrder.New(
                RepairOrderId.New(),
                request.Title,
                request.Description,
                request.OrderNumber,
                request.DeviceModel,
                request.EstimatedCost,
                request.IsUrgent,
                request.Status,
                request.EstimatedCompletionDate,
                request.Attributes,
                request.DeviceId.HasValue ? new DeviceId(request.DeviceId.Value) : null,
                request.TechnicianId.HasValue ? new TechnicianId(request.TechnicianId.Value) : null);

            order.SyncServices(serviceTypeIds);

            var saved = await repairOrderRepository.Add(order, cancellationToken);

            await emailSendingService.SendEmailAsync(
                "admin@techrepair.local",
                $"New repair order: {saved.Title}",
                $"Repair order '{saved.Title}' ({saved.OrderNumber}) has been created.",
                cancellationToken);

            return saved;
        }
        catch (Exception exception)
        {
            return new RepairOrderUnhandledException(RepairOrderId.Empty(), exception);
        }
    }
}