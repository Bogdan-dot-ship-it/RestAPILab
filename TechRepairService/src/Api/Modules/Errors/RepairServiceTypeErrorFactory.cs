using Application.RepairServiceTypes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RepairServiceTypeErrorFactory
{
    public static ObjectResult ToObjectResult(this RepairServiceTypeException error)
    {
        var statusCode = error switch
        {
            RepairServiceTypeAlreadyExistsException => StatusCodes.Status409Conflict,
            RepairServiceTypeNotFoundException => StatusCodes.Status404NotFound,
            RepairServiceTypeUnhandledException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Repair service type error handler is not implemented.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = error.GetType().Name,
            Detail = error.Message
        };

        return new ObjectResult(problemDetails) { StatusCode = statusCode };
    }
}