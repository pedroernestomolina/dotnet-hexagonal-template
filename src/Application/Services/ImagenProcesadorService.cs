using System.Text;
using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Procesa imágenes recibidas en Base64: valida formato real por firma binaria,
/// coherencia con el MIME declarado y tamaño máximo; luego delega el guardado
/// al puerto <see cref="IImagenStorageService"/>.
///
/// Formatos soportados por defecto: JPEG, PNG y WEBP.
/// </summary>
public sealed class ImagenProcesadorService(
    IImagenStorageService storage,
    ILogger<ImagenProcesadorService> logger) : IImagenProcesadorService
{
    private const int TamanoMaximoBytes = 5 * 1024 * 1024; // 5 MB
    private const string MarcadorBase64 = ";base64,";

    public async Task<Result<ImagenAlmacenada>> ProcesarYGuardarBase64Async(
        string imagenBase64,
        string subCarpeta,
        string nombreCampo = "ImagenBase64",
        CancellationToken ct = default)
    {
        var decodificacion = Decodificar(imagenBase64, nombreCampo);
        if (!decodificacion.IsSuccess || decodificacion.Data is null)
        {
            return Result<ImagenAlmacenada>.Failure(
                decodificacion.Message,
                decodificacion.ErrorCode,
                decodificacion.Errors);
        }

        var (contenido, extension, mimeType) = decodificacion.Data.Value;
        var almacenada = await storage.GuardarAsync(
            contenido,
            extension,
            mimeType,
            string.IsNullOrWhiteSpace(subCarpeta) ? "general" : subCarpeta.Trim(),
            ct);

        logger.LogInformation(
            "Imagen almacenada {NombreArchivo} ({TamanoBytes} bytes) en {SubCarpeta}",
            almacenada.NombreArchivo,
            almacenada.TamanoBytes,
            subCarpeta);

        return Result<ImagenAlmacenada>.Success(almacenada, "Imagen almacenada correctamente.");
    }

    private static Result<(byte[] Contenido, string Extension, string MimeType)?> Decodificar(
        string imagenBase64,
        string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(imagenBase64))
        {
            return Fallo(
                "La imagen es obligatoria.",
                "val_imagen_requerida",
                [$"Debe enviar el campo {nombreCampo} en Base64."]);
        }

        var payload = imagenBase64.Trim();
        string? mimeDeclarado = null;

        if (payload.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
            && payload.Contains(MarcadorBase64, StringComparison.OrdinalIgnoreCase))
        {
            var indiceMarcador = payload.IndexOf(MarcadorBase64, StringComparison.OrdinalIgnoreCase);
            mimeDeclarado = payload["data:".Length..indiceMarcador].Trim();
            payload = payload[(indiceMarcador + MarcadorBase64.Length)..];
        }

        byte[] contenido;
        try
        {
            contenido = Convert.FromBase64String(payload);
        }
        catch (FormatException)
        {
            return Fallo(
                "La imagen enviada no tiene un Base64 válido.",
                "val_imagen_base64_invalido",
                [$"Verifique el contenido del campo {nombreCampo}."]);
        }

        if (contenido.Length == 0)
        {
            return Fallo(
                "La imagen enviada está vacía.",
                "val_imagen_vacia",
                ["Debe enviar una imagen con contenido."]);
        }

        if (contenido.Length > TamanoMaximoBytes)
        {
            return Fallo(
                "La imagen excede el tamaño máximo permitido de 5 MB.",
                "val_imagen_tamano",
                [$"El tamaño máximo permitido es {TamanoMaximoBytes} bytes."]);
        }

        var (extension, mimeReal) = DetectarFormato(contenido);
        if (extension is null || mimeReal is null)
        {
            return Fallo(
                "Formato de imagen no permitido. Solo se admite JPEG, PNG o WEBP.",
                "val_imagen_formato",
                ["No se pudo validar la firma binaria del archivo."]);
        }

        if (!string.IsNullOrWhiteSpace(mimeDeclarado)
            && !string.Equals(mimeDeclarado, mimeReal, StringComparison.OrdinalIgnoreCase))
        {
            return Fallo(
                "El tipo MIME declarado no coincide con el contenido de la imagen.",
                "val_imagen_mime",
                [$"MIME declarado: {mimeDeclarado}. MIME detectado: {mimeReal}."]);
        }

        return Result<(byte[], string, string)?>.Success((contenido, extension, mimeReal));
    }

    /// <summary>Detecta el formato leyendo la firma binaria (magic numbers).</summary>
    private static (string? Extension, string? MimeType) DetectarFormato(byte[] contenido)
    {
        var esJpeg = contenido.Length >= 3
            && contenido[0] == 0xFF && contenido[1] == 0xD8 && contenido[2] == 0xFF;
        if (esJpeg)
        {
            return (".jpg", "image/jpeg");
        }

        var esPng = contenido.Length >= 8
            && contenido[0] == 0x89 && contenido[1] == 0x50
            && contenido[2] == 0x4E && contenido[3] == 0x47;
        if (esPng)
        {
            return (".png", "image/png");
        }

        var esWebp = contenido.Length >= 12
            && Encoding.ASCII.GetString(contenido, 0, 4) == "RIFF"
            && Encoding.ASCII.GetString(contenido, 8, 4) == "WEBP";
        if (esWebp)
        {
            return (".webp", "image/webp");
        }

        return (null, null);
    }

    private static Result<(byte[] Contenido, string Extension, string MimeType)?> Fallo(
        string mensaje,
        string errorCode,
        IReadOnlyList<string> errores)
        => Result<(byte[], string, string)?>.Failure(mensaje, errorCode, errores);
}
