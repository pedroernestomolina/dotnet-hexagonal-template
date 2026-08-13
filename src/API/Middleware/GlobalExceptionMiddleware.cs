using System.Diagnostics;
using System.Text.Json;
using API.Models;
using Domain.Exceptions;

namespace API.Middleware;

/// <summary>
/// Middleware único de manejo de errores, logging estructurado y trazabilidad.
///
/// Mapeo de excepciones:
///   DomainException                    -> ex.HttpStatusCode + ex.ErrorCode
///   FluentValidation.ValidationException -> 400 (detectada por reflexión, sin dependencia directa)
///   OperationCanceledException         -> 499 Client Closed Request (sin log de error)
///   Exception                          -> 500
///
/// Cada respuesta incluye el TraceId para poder correlacionar el error con los logs.
/// REGLA: los controllers NO deben usar try/catch para excepciones de dominio.
/// </summary>
public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    IWebHostEnvironment env)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        try
        {
            await next(context);
        }
        catch (OperationCanceledException ex) when (context.RequestAborted.IsCancellationRequested)
        {
            // Cancelación iniciada por el cliente: no es un error del servidor.
            logger.LogInformation(
                "Solicitud cancelada por el cliente. Ruta {Ruta}, TraceId {TraceId}",
                context.Request.Path.Value,
                traceId);

            await EscribirRespuestaAsync(context, ex, traceId);
        }
        catch (DomainException ex)
        {
            logger.LogWarning(
                "Excepción de dominio {TipoExcepcion} en {Ruta}. ErrorCode {ErrorCode}, TraceId {TraceId}",
                ex.GetType().Name,
                context.Request.Path.Value,
                ex.ErrorCode,
                traceId);

            await EscribirRespuestaAsync(context, ex, traceId);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Excepción no controlada en {Ruta}. TraceId {TraceId}",
                context.Request.Path.Value,
                traceId);

            await EscribirRespuestaAsync(context, ex, traceId);
        }
    }

    private async Task EscribirRespuestaAsync(HttpContext context, Exception ex, string traceId)
    {
        if (context.Response.HasStarted)
        {
            // La respuesta ya se estaba enviando: no se puede reescribir el cuerpo.
            return;
        }

        context.Response.Clear();
        context.Response.ContentType = "application/json";
        context.Response.Headers["X-Trace-Id"] = traceId;

        ApiResponse<object> respuesta;
        switch (ex)
        {
            case DomainException domainException:
                context.Response.StatusCode = domainException.HttpStatusCode;
                respuesta = ApiResponse<object>.ErrorResponse(
                    domainException.Message,
                    domainException.Errors,
                    domainException.ErrorCode);
                break;

            case OperationCanceledException:
                context.Response.StatusCode = 499; // Client Closed Request
                respuesta = ApiResponse<object>.ErrorResponse(
                    "La solicitud fue cancelada por el cliente.",
                    errorCode: ApiErrorCodes.RequestCancelled);
                break;

            default:
                if (EsExcepcionDeFluentValidation(ex, out var erroresValidacion))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    respuesta = ApiResponse<object>.ErrorResponse(
                        "Se encontraron errores de validación.",
                        erroresValidacion,
                        ApiErrorCodes.ValidationError);
                    break;
                }

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                respuesta = ApiResponse<object>.ErrorResponse(
                    "Error interno del servidor.",
                    env.IsDevelopment()
                        ? [ex.Message, $"TraceId: {traceId}"]
                        : ["Contacte al administrador del sistema.", $"TraceId: {traceId}"],
                    ApiErrorCodes.InternalError);
                break;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta, JsonOptions));
    }

    /// <summary>
    /// Detecta FluentValidation.ValidationException por reflexión para que la plantilla
    /// funcione con o sin el paquete FluentValidation instalado.
    /// </summary>
    private static bool EsExcepcionDeFluentValidation(Exception ex, out IReadOnlyList<string> errores)
    {
        if (!string.Equals(
                ex.GetType().FullName,
                "FluentValidation.ValidationException",
                StringComparison.Ordinal))
        {
            errores = [];
            return false;
        }

        var propiedadErrores = ex.GetType().GetProperty("Errors");
        if (propiedadErrores?.GetValue(ex) is not System.Collections.IEnumerable erroresCrudos)
        {
            errores = [ex.Message];
            return true;
        }

        var recolectados = new List<string>();
        foreach (var error in erroresCrudos)
        {
            if (error?.GetType().GetProperty("ErrorMessage")?.GetValue(error) is string mensaje
                && !string.IsNullOrWhiteSpace(mensaje))
            {
                recolectados.Add(mensaje);
            }
        }

        errores = recolectados.Count > 0 ? recolectados : [ex.Message];
        return true;
    }
}
