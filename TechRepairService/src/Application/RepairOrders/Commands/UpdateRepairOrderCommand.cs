using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.RepairOrders.Exceptions;
using Domain.Devices;
using Domain.RepairOrders;
using Domain.RepairServiceTypes;
using Domain.Technicians;
using LanguageExt;
using MediatR;

namespace Application.RepairOrders.Commands;

public record UpdateRepairOrderCommand : IRequest<Either<RepairOrderException, RepairOrder>>
{
    public required Guid Id { get; init; }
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

public class UpdateRepairOrderCommandHandler(
    IRepairOrderRepository repairOrderRepository,
    IRepairServiceTypeRepository serviceTypeRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRepairOrderCommand, Either<RepairOrderException, RepairOrder>>
{
    public async Task<Either<RepairOrderException, RepairOrder>> Handle(
        UpdateRepairOrderCommand request,
        CancellationToken cancellationToken)
    {
        var repairOrderId = new RepairOrderId(request.Id);

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var orderOption = await repairOrderRepository.GetById(repairOrderId, cancellationToken);
            if (orderOption.IsNone)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new RepairOrderNotFoundException(repairOrderId);
            }

            var order = orderOption.Match(x => x, () => throw new InvalidOperationException());

            var existingTitle = await repairOrderRepository.GetByTitle(request.Title, cancellationToken);
            var titleConflict = existingTitle.Match(x => x.Id != order.Id, () => false);
            if (titleConflict)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new RepairOrderAlreadyExistsException(order.Id);
            }

            var existingNumber = await repairOrderRepository.GetByOrderNumber(request.OrderNumber, cancellationToken);
            var numberConflict = existingNumber.Match(x => x.Id != order.Id, () => false);
            if (numberConflict)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new RepairOrderAlreadyExistsException(order.Id);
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
                await transaction.RollbackAsync(cancellationToken);
                return new RepairOrderGroupsNotFoundException(order.Id, missingIds);
            }

            order.UpdateDetails(
                request.Title,
                request.Description,
                request.Attributes,
                request.DeviceModel,
                request.EstimatedCost,
                request.IsUrgent,
                request.Status,
                request.EstimatedCompletionDate,
                request.DeviceId.HasValue ? new DeviceId(request.DeviceId.Value) : null,
                request.TechnicianId.HasValue ? new TechnicianId(request.TechnicianId.Value) : null);

            order.SyncServices(requestedGroupIds);

            var updated = await repairOrderRepository.Update(order, cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return updated;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new RepairOrderUnhandledException(repairOrderId, exception);
        }
    }
}