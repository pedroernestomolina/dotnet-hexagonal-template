using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Adapters;

/// <summary>
/// Almacenamiento de imágenes en el sistema de archivos local, bajo la carpeta pública
/// servida por UseStaticFiles en Program.cs.
///
/// Configuración (appsettings o variables Storage__*):
///   Storage:RootPath   -> raíz física. Si está vacío se usa el ContentRoot del proceso.
///   Storage:UploadFolder -> carpeta pública (por defecto "upload").
///   Storage:PublicBaseUrl -> prefijo absoluto opcional para las URLs devueltas.
///
/// Para migrar a almacenamiento externo (S3, Azure Blob) basta implementar
/// IImagenStorageService en otro adaptador y cambiar el registro en la DI.
/// </summary>
public sealed class LocalFileImagenStorageService(
    IConfiguration configuration,
    ILogger<LocalFileImagenStorageService> logger) : IImagenStorageService
{
    public async Task<ImagenAlmacenada> GuardarAsync(
        byte[] contenido,
        string extension,
        string mimeType,
        string subCarpeta,
        CancellationToken ct = default)
    {
        var carpetaUpload = ObtenerCarpetaUpload();
        var carpetaDestino = Path.Combine(carpetaUpload, subCarpeta);
        Directory.CreateDirectory(carpetaDestino);

        var nombreArchivo = $"{Guid.NewGuid():N}{extension}";
        var rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);

        await File.WriteAllBytesAsync(rutaFisica, contenido, ct);

        var carpetaPublica = ObtenerNombreCarpetaPublica();
        var rutaRelativa = $"/{carpetaPublica}/{subCarpeta}/{nombreArchivo}";
        var baseUrl = (configuration["Storage:PublicBaseUrl"] ?? string.Empty).TrimEnd('/');

        logger.LogInformation("Imagen guardada en {RutaFisica}", rutaFisica);

        return new ImagenAlmacenada
        {
            NombreArchivo = nombreArchivo,
            RutaRelativa = rutaRelativa,
            UrlPublica = $"{baseUrl}{rutaRelativa}",
            Extension = extension,
            MimeType = mimeType,
            TamanoBytes = contenido.Length
        };
    }

    public Task<Result> EliminarAsync(string rutaRelativa, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rutaRelativa))
        {
            return Task.FromResult(Result.Failure(
                "La ruta del archivo es obligatoria.",
                "val_required_field"));
        }

        var carpetaPublica = ObtenerNombreCarpetaPublica();
        var rutaNormalizada = rutaRelativa.TrimStart('/');
        if (rutaNormalizada.StartsWith($"{carpetaPublica}/", StringComparison.OrdinalIgnoreCase))
        {
            rutaNormalizada = rutaNormalizada[(carpetaPublica.Length + 1)..];
        }

        // Evita path traversal fuera de la carpeta de uploads.
        var carpetaUpload = ObtenerCarpetaUpload();
        var rutaFisica = Path.GetFullPath(Path.Combine(carpetaUpload, rutaNormalizada));
        if (!rutaFisica.StartsWith(Path.GetFullPath(carpetaUpload), StringComparison.Ordinal))
        {
            logger.LogWarning("Intento de eliminar un archivo fuera de la carpeta pública");
            return Task.FromResult(Result.Failure(
                "La ruta indicada no es válida.",
                "val_invalid_filter"));
        }

        if (!File.Exists(rutaFisica))
        {
            return Task.FromResult(Result.Failure("El archivo no existe.", "res_not_found"));
        }

        File.Delete(rutaFisica);
        logger.LogInformation("Archivo eliminado {RutaFisica}", rutaFisica);
        return Task.FromResult(Result.Success("Archivo eliminado correctamente."));
    }

    private string ObtenerCarpetaUpload()
    {
        var rootPath = configuration["Storage:RootPath"];
        if (string.IsNullOrWhiteSpace(rootPath))
        {
            rootPath = Directory.GetCurrentDirectory();
        }

        return Path.Combine(rootPath, ObtenerNombreCarpetaPublica());
    }

    private string ObtenerNombreCarpetaPublica()
    {
        var carpeta = configuration["Storage:UploadFolder"];
        return string.IsNullOrWhiteSpace(carpeta) ? "upload" : carpeta.Trim('/');
    }
}
