using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

/// <summary>
/// Endpoints de diagnóstico y contrato para el frontend.
/// Complementa el health check de infraestructura expuesto en /health.
/// </summary>
public sealed class DiagnosticoController : ApiControllerBase
{
    /// <summary>
    /// Devuelve el catálogo de códigos de error de la API para que el frontend
    /// pueda mapear mensajes y comportamientos sin adivinar.
    /// </summary>
    [HttpPost("codigos-error")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ApiErrorCodeDefinition>>), StatusCodes.Status200OK)]
    public IActionResult CodigosError()
    {
        return Ok(ApiResponse<IReadOnlyList<ApiErrorCodeDefinition>>.SuccessResponse(
            ApiErrorCodeCatalog.Definitions,
            "Catálogo de códigos de error."));
    }

    /// <summary>Verificación simple de que la API responde (no toca la base de datos).</summary>
    [HttpPost("ping")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult Ping()
    {
        var datos = new
        {
            Estado = "ok",
            FechaUtc = DateTime.UtcNow,
            Ambiente = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"
        };

        return Ok(ApiResponse<object>.SuccessResponse(datos, "API operativa."));
    }
}
