namespace Domain.Exceptions;

/// <summary>
/// Excepción base de dominio. Toda excepción de dominio DEBE heredar de esta clase
/// y DEBE ser sealed. El GlobalExceptionMiddleware la traduce automáticamente
/// a una respuesta HTTP estandarizada.
/// Nomenclatura obligatoria: {Sustantivo}{Condicion}Exception.
/// </summary>
public abstract class DomainException(string message, IReadOnlyList<string>? errors = null)
    : Exception(message)
{
    public abstract string ErrorCode { get; }

    public abstract int HttpStatusCode { get; }

    public IReadOnlyList<string> Errors { get; } = errors ?? [];
}
