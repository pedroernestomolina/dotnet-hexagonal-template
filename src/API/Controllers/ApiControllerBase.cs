using API.Models;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Base de todos los controllers. Centraliza la traducción de <see cref="Result{T}"/>
/// a <see cref="IActionResult"/> con <see cref="ApiResponse{T}"/>, evitando repetir
/// la misma lógica de mapeo de códigos de error en cada endpoint.
///
/// Recordatorio de reglas:
/// - Todos los endpoints usan [HttpPost("accion")].
/// - No usar try/catch para excepciones de dominio: el middleware global las maneja.
/// - Pasar siempre HttpContext.RequestAborted a los casos de uso.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Token de cancelación de la solicitud en curso.</summary>
    protected CancellationToken RequestCancellationToken => HttpContext.RequestAborted;

    protected IActionResult FromResult<T>(Result<T> result, string? mensajeExito = null)
    {
        if (result.IsSuccess && result.Data is not null)
        {
            return Ok(ApiResponse<T>.SuccessResponse(result.Data, mensajeExito ?? result.Message));
        }

        return ErrorFrom(result.Message, result.ErrorCode, result.Errors);
    }

    protected IActionResult FromResult(Result result, string? mensajeExito = null)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<object?>.SuccessResponse(null, mensajeExito ?? result.Message));
        }

        return ErrorFrom(result.Message, result.ErrorCode, result.Errors);
    }

    private IActionResult ErrorFrom(
        string message,
        string? errorCode,
        IReadOnlyList<string> errors)
    {
        var respuesta = ApiResponse<object>.ErrorResponse(message, errors, errorCode);

        return errorCode switch
        {
            ApiErrorCodes.NotFound => NotFound(respuesta),
            ApiErrorCodes.Duplicated => Conflict(respuesta),
            ApiErrorCodes.RuleViolated => UnprocessableEntity(respuesta),
            ApiErrorCodes.AccesoDenegado => StatusCode(StatusCodes.Status403Forbidden, respuesta),
            ApiErrorCodes.CredencialesIncorrectas => Unauthorized(respuesta),
            _ => BadRequest(respuesta)
        };
    }
}
