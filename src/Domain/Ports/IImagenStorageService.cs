using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de almacenamiento de imágenes ya validadas.
/// La implementación por defecto guarda en disco bajo la carpeta pública "upload".
/// </summary>
public interface IImagenStorageService
{
    Task<ImagenAlmacenada> GuardarAsync(
        byte[] contenido,
        string extension,
        string mimeType,
        string subCarpeta,
        CancellationToken ct = default);

    Task<Result> EliminarAsync(string rutaRelativa, CancellationToken ct = default);
}
