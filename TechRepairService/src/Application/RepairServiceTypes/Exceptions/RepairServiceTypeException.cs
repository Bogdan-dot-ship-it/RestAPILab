using Domain.RepairServiceTypes;

namespace Application.RepairServiceTypes.Exceptions;

public abstract class RepairServiceTypeException(
    RepairServiceTypeId serviceTypeId,
    string message,
    Exception? innerException = null)
    : Exception(message, innerException)
{
    public RepairServiceTypeId ServiceTypeId { get; } = serviceTypeId;
}

public class RepairServiceTypeAlreadyExistsException(RepairServiceTypeId serviceTypeId)
    : RepairServiceTypeException(serviceTypeId, $"Repair service type already exists under id {serviceTypeId}");

public class RepairServiceTypeNotFoundException(RepairServiceTypeId serviceTypeId)
    : RepairServiceTypeException(serviceTypeId, $"Repair service type not found under id {serviceTypeId}");

public class RepairServiceTypeUnhandledException(RepairServiceTypeId serviceTypeId, Exception? innerException = null)
    : RepairServiceTypeException(serviceTypeId, $"Unhandled exception under id {serviceTypeId}", innerException);