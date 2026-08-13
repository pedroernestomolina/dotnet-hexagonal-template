using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de procesamiento de imágenes recibidas en Base64:
/// valida formato, tamaño y coherencia MIME antes de almacenarlas.
/// </summary>
public interface IImagenProcesadorService
{
    Task<Result<ImagenAlmacenada>> ProcesarYGuardarBase64Async(
        string imagenBase64,
        string subCarpeta,
        string nombreCampo = "ImagenBase64",
        CancellationToken ct = default);
}
