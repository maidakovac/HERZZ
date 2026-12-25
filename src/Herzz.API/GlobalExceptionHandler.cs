using Herzz.Model.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Herzz.API;

/// <summary>Jedino mjesto na kojem se izuzeci pretvaraju u HTTP odgovore.</summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = CreateProblem(exception);
        var status = problem.Status ?? StatusCodes.Status500InternalServerError;
        if (status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Neočekivana greška: {Method} {Path}, trag {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, problem.GetType(), cancellationToken);
        return true;
    }

    private static ProblemDetails CreateProblem(Exception exception) => exception switch
    {
        FieldValidationException field => new ValidationProblemDetails(
            new Dictionary<string, string[]> { [field.Field] = [field.Message] })
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Provjerite unesene podatke."
        },
        BusinessException => Create(StatusCodes.Status400BadRequest, exception.Message),
        InvalidCredentialsException => Create(StatusCodes.Status401Unauthorized, exception.Message),
        NotFoundException => Create(StatusCodes.Status404NotFound, exception.Message),
        PaymentProviderException => Create(StatusCodes.Status502BadGateway, exception.Message),
        DbUpdateConcurrencyException => Create(
            StatusCodes.Status409Conflict, "Zapis je u međuvremenu izmijenjen. Osvježite prikaz i pokušajte ponovo."),
        _ => Create(StatusCodes.Status500InternalServerError, "Došlo je do neočekivane greške. Pokušajte ponovo.")
    };

    private static ProblemDetails Create(int status, string title) => new() { Status = status, Title = title };
}
