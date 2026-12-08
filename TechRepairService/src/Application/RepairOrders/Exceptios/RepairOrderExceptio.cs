using Domain.RepairOrders;
using Domain.RepairServiceTypes;

namespace Application.RepairOrders.Exceptions;

public abstract class RepairOrderException(RepairOrderId repairOrderId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public RepairOrderId RepairOrderId { get; } = repairOrderId;
}

public class RepairOrderAlreadyExistsException(RepairOrderId repairOrderId)
    : RepairOrderException(repairOrderId, $"Repair order already exists under id {repairOrderId}");

public class RepairOrderNotFoundException(RepairOrderId repairOrderId)
    : RepairOrderException(repairOrderId, $"Repair order not found under id {repairOrderId}");

public class RepairOrderGroupsNotFoundException(
    RepairOrderId repairOrderId,
    IReadOnlyCollection<RepairServiceTypeId> missingGroupIds)
    : RepairOrderException(
        repairOrderId,
        $"Service types not found: {string.Join(", ", missingGroupIds.Select(x => x.Value))}")
{
    public IReadOnlyCollection<RepairServiceTypeId> MissingGroupIds { get; } = missingGroupIds;
}

public class RepairOrderUnhandledException(RepairOrderId repairOrderId, Exception? innerException = null)
    : RepairOrderException(repairOrderId, $"Unhandled exception under id {repairOrderId}", innerException);