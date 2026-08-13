using API.Models;
using Application.DTOs;
using Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Endpoints de generación de reportes PDF.
/// Devuelve el archivo en Base64 dentro de ApiResponse para mantener un contrato JSON único.
/// Si necesita descarga directa, use File(bytes, mimeType, nombreArchivo) en una acción POST.
/// </summary>
public sealed class ReporteController(
    GenerarReporteEjemploPdfUseCase generarReporteUseCase) : ApiControllerBase
{
    [HttpPost("ejemplo-pdf")]
    [ProducesResponseType(typeof(ApiResponse<ArchivoGeneradoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EjemploPdf([FromBody] GenerarReporteEjemploDto request)
    {
        var result = await generarReporteUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }

    [HttpPost("ejemplo-pdf-descarga")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EjemploPdfDescarga([FromBody] GenerarReporteEjemploDto request)
    {
        var result = await generarReporteUseCase.ExecuteAsync(request, RequestCancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return FromResult(result);
        }

        var contenido = Convert.FromBase64String(result.Data.Base64);
        return File(contenido, result.Data.MimeType, result.Data.NombreArchivo);
    }
}
