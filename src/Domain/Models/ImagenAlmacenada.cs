namespace Domain.Models;

/// <summary>
/// Resultado de almacenar una imagen procesada.
/// </summary>
public sealed class ImagenAlmacenada
{
    public string NombreArchivo { get; init; } = string.Empty;
    public string RutaRelativa { get; init; } = string.Empty;
    public string UrlPublica { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;
    public string MimeType { get; init; } = string.Empty;
    public int TamanoBytes { get; init; }
}
