using Contracts;
using Microsoft.AspNetCore.Mvc;
using PetFamily.Domain.Shared;

namespace PetFamily.Web.Controllers;

public static class ErrorExtensions
{
    public static ActionResult ToActionResult(this Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        var response = new ErrorResponse(error.Code, error.Message);

        return new ObjectResult(response)
        {
            StatusCode = statusCode
        };
    }
}