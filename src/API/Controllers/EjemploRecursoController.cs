using API.Models;
using Application.DTOs;
using Application.UseCase;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Controller de referencia del módulo de ejemplo.
/// Rutas: POST /api/v1/EjemploRecurso/{accion}
///
/// REGLA 15: todos los endpoints usan POST con acción explícita en la ruta.
/// Para proteger el recurso agregue [Authorize] a nivel de clase o de acción.
/// </summary>
public sealed class EjemploRecursoController(
    AgregarEjemploRecursoUseCase agregarUseCase,
    EditarEjemploRecursoUseCase editarUseCase,
    CambiarEstadoEjemploRecursoUseCase cambiarEstadoUseCase,
    ObtenerEjemploRecursoUseCase obtenerUseCase,
    ListarEjemploRecursoUseCase listarUseCase) : ApiControllerBase
{
    [HttpPost("agregar")]
    [ProducesResponseType(typeof(ApiResponse<EjemploRecursoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Agregar([FromBody] CrearEjemploRecursoDto request)
    {
        var result = await agregarUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }

    [HttpPost("editar")]
    [ProducesResponseType(typeof(ApiResponse<EjemploRecursoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar([FromBody] EditarEjemploRecursoDto request)
    {
        var result = await editarUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }

    [HttpPost("cambiar-estado")]
    [ProducesResponseType(typeof(ApiResponse<EjemploRecursoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado([FromBody] CambiarEstadoEjemploRecursoDto request)
    {
        var result = await cambiarEstadoUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }

    [HttpPost("obtener")]
    [ProducesResponseType(typeof(ApiResponse<EjemploRecursoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener([FromBody] ObtenerEjemploRecursoDto request)
    {
        var result = await obtenerUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }

    [HttpPost("lista")]
    [ProducesResponseType(typeof(ApiResponse<PaginadoDto<EjemploRecursoResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar([FromBody] ListarEjemploRecursoDto request)
    {
        var result = await listarUseCase.ExecuteAsync(request, RequestCancellationToken);
        return FromResult(result);
    }
}
