using Domain.Base;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Api.Handlers;

/// <summary>
/// Manejador global de excepciones (.NET 8+ IExceptionHandler).
/// Captura excepciones no controladas y retorna ProblemDetails estándar RFC 9457.
///
/// Registro en Program.cs:
///   builder.Services.AddExceptionHandler&lt;GlobalExceptionHandler&gt;();
///   builder.Services.AddProblemDetails();
///   app.UseExceptionHandler();
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken ct)
    {
        var (status, title, errors) = exception switch
        {
            ValidationException ve => (
                HttpStatusCode.BadRequest,
                "Errores de validación.",
                ve.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToArray()),

            DomainException de => (
                HttpStatusCode.UnprocessableEntity,
                de.Message,
                de.Errors.Select(kv => $"{kv.Key}: {kv.Value}").ToArray()),

            _ => (HttpStatusCode.InternalServerError, "Error interno del servidor.", Array.Empty<string>())
        };

        if (status == HttpStatusCode.InternalServerError)
            logger.LogError(exception, "Excepción no controlada: {Message}", exception.Message);

        var problem = new ProblemDetails
        {
            Status = (int)status,
            Title  = title,
            Type   = $"https://httpstatuses.com/{(int)status}",
        };

        if (errors.Length > 0)
            problem.Extensions["errors"] = errors;

        context.Response.StatusCode = (int)status;
        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
