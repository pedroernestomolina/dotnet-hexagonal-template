namespace Domain.Models;

/// <summary>
/// Mensaje de correo independiente del proveedor.
/// El adaptador de infraestructura decide cómo enviarlo (Resend, SMTP, etc.).
/// </summary>
public sealed class MensajeCorreo
{
    public IReadOnlyList<string> Destinatarios { get; init; } = [];
    public string Asunto { get; init; } = string.Empty;
    public string CuerpoHtml { get; init; } = string.Empty;
    public string? CuerpoTexto { get; init; }
    public IReadOnlyList<string> CopiaOculta { get; init; } = [];
}
