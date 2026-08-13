using API.Models;
using Application.DTOs;
using Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Endpoints de cuenta. Incluye el flujo base de recuperación de clave por OTP
/// listo para conectar con su tabla de usuarios.
/// </summary>
public sealed class CuentaController(
    SolicitarRecuperacionClaveUseCase solicitarRecuperacionUseCase) : ApiControllerBase
{
    [HttpPost("recuperar-clave")]
    [ProducesResponseType(typeof(ApiResponse<SolicitudRecuperacionClaveResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RecuperarClave([FromBody] SolicitarRecuperacionClaveDto request)
    {
        var result = await solicitarRecuperacionUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }
}
