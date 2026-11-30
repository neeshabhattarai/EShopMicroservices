using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using FluentValidation.TestHelper;

namespace BuildingBlocks.Exceptions.Handler;

public class CustomExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (string title, string details, int statusCode) details = exception switch
        {
            NotFoundException => ("Not Found", exception.Message, StatusCodes.Status404NotFound),
            FluentValidation.ValidationException validationTestException => ("Validation Error", string.Join(", ", validationTestException.Errors.Select(x => x.ErrorMessage)), StatusCodes.Status400BadRequest),
            _ => ("Internal Server Error", exception.Message, StatusCodes.Status500InternalServerError)
        };
        ProblemDetails problemDetails = new()
        {
            Title = details.title,
            Detail = details.details,
            Status = details.statusCode
        };
        httpContext.Response.StatusCode = details.statusCode;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
