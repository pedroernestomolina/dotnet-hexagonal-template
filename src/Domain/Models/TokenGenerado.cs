namespace Domain.Models;

/// <summary>
/// Token de acceso emitido por el generador de tokens.
/// </summary>
public sealed class TokenGenerado
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiraEnUtc { get; init; }
    public string TipoToken { get; init; } = "Bearer";
}
