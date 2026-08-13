using API.Models;
using Application.DTOs;
using Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Endpoints de notificación en tiempo real sobre SignalR.
/// El hub se expone en /hub/notificaciones; los clientes pueden invocar
/// UnirseAGrupo / SalirDeGrupo para filtrar los eventos que reciben.
/// </summary>
public sealed class NotificacionController(NotificarEventoUseCase notificarEventoUseCase)
    : ApiControllerBase
{
    [HttpPost("emitir")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Emitir([FromBody] NotificarEventoDto request)
    {
        var result = await notificarEventoUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }
}
