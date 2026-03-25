namespace Domain.Base;

/// <summary>
/// DTO de respuesta de error que el GlobalExceptionHandler serializa al cliente.
/// </summary>
public sealed class ExceptionBase(Guid traceId, string message, string? details = null)
{
    public Guid TraceId { get; } = traceId;
    public string Message { get; } = message;
    public string? Details { get; } = details;
}
