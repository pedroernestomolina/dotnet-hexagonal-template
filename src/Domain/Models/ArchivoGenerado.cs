namespace Domain.Models;

/// <summary>
/// Archivo binario generado por la aplicación (por ejemplo un PDF).
/// Se expone en Base64 para poder devolverlo dentro de una respuesta JSON estándar.
/// </summary>
public sealed class ArchivoGenerado
{
    public string NombreArchivo { get; init; } = string.Empty;
    public string MimeType { get; init; } = "application/octet-stream";
    public string Base64 { get; init; } = string.Empty;
    public int TamanoBytes { get; init; }

    public static ArchivoGenerado Desde(byte[] contenido, string nombreArchivo, string mimeType)
    {
        return new ArchivoGenerado
        {
            NombreArchivo = nombreArchivo,
            MimeType = mimeType,
            Base64 = Convert.ToBase64String(contenido),
            TamanoBytes = contenido.Length
        };
    }
}
