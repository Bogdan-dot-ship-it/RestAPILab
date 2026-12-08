using Application.RepairOrders.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RepairOrderErrorFactory
{
    public static ObjectResult ToObjectResult(this RepairOrderException error)
    {
        var statusCode = error switch
        {
            RepairOrderAlreadyExistsException => StatusCodes.Status409Conflict,
            RepairOrderNotFoundException => StatusCodes.Status404NotFound,
            RepairOrderGroupsNotFoundException => StatusCodes.Status404NotFound,
            RepairOrderUnhandledException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Repair order error handler is not implemented.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = error.GetType().Name,
            Detail = error.Message
        };

        if (error is RepairOrderGroupsNotFoundException groupsNotFound)
        {
            problemDetails.Extensions["missingGroupIds"] = groupsNotFound.MissingGroupIds
                .Select(x => x.Value)
                .ToArray();
        }

        return new ObjectResult(problemDetails) { StatusCode = statusCode };
    }
}