using API.Models;
using Application.DTOs;
using Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Endpoints de manipulación de imágenes.
/// La imagen se envía en Base64 (o data URL) y se valida por firma binaria antes de guardarse.
/// </summary>
public sealed class ArchivoController(GuardarImagenUseCase guardarImagenUseCase) : ApiControllerBase
{
    [HttpPost("guardar-imagen")]
    [ProducesResponseType(typeof(ApiResponse<ImagenAlmacenadaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GuardarImagen([FromBody] GuardarImagenDto request)
    {
        var result = await guardarImagenUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }
}
