namespace FactorialService.Models;

/// <summary>
/// DTO para respuestas de error de la API.
/// </summary>
public class ApiErrorResponse
{
    /// <summary>
    /// Código de estado HTTP.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Mensaje de error principal.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detalles adicionales del error (opcional).
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Identificador único de la solicitud para seguimiento.
    /// </summary>
    public string? TraceId { get; set; }

    /// <summary>
    /// Marca de tiempo del error.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
