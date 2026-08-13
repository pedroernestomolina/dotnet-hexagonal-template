using Application.DTOs;
using Application.Mappers;
using Domain.Models;
using Domain.Ports;

namespace Application.UseCase;

/// <summary>
/// Solicita el envío del OTP de recuperación de clave.
/// </summary>
public sealed class SolicitarRecuperacionClaveUseCase(IRecuperacionClaveService service)
{
    public async Task<Result<SolicitudRecuperacionClaveResponseDto>> ExecuteAsync(
        SolicitarRecuperacionClaveDto request,
        CancellationToken ct = default)
    {
        var result = await service.SolicitarAsync(request.Correo, request.NombreDestinatario, ct);
        if (!result.IsSuccess || result.Data is null)
        {
            return Result<SolicitudRecuperacionClaveResponseDto>.Failure(
                result.Message,
                result.ErrorCode,
                result.Errors);
        }

        return Result<SolicitudRecuperacionClaveResponseDto>.Success(
            new SolicitudRecuperacionClaveResponseDto
            {
                Correo = result.Data.Correo,
                ExpiraEnUtc = result.Data.ExpiraEnUtc,
                VigenciaMinutos = result.Data.VigenciaMinutos
            },
            result.Message);
    }
}

/// <summary>
/// Genera un reporte PDF tabular. Es el punto de partida para cualquier reporte:
/// lo único que debe cambiar es el origen de los datos.
///
/// PENDIENTE DE NEGOCIO: reemplace <see cref="ObtenerFilasDemostracion"/> por una consulta
/// a su repositorio (por ejemplo `repository.ObtenerPaginadoAsync(filtro, ct)`), manteniendo
/// la construcción de <see cref="ReporteTabular"/> tal como está.
/// </summary>
public sealed class GenerarReporteEjemploPdfUseCase(IReportePdfService reportePdfService)
{
    public async Task<Result<ArchivoGeneradoDto>> ExecuteAsync(
        GenerarReporteEjemploDto request,
        CancellationToken ct = default)
    {
        var filas = ObtenerFilasDemostracion(request.RegistrosPorPagina);

        var reporte = new ReporteTabular
        {
            Titulo = string.IsNullOrWhiteSpace(request.Titulo)
                ? "Reporte de ejemplo"
                : request.Titulo.Trim(),
            Subtitulo = $"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}",
            PieDePagina = "Documento generado automáticamente por la API.",
            Encabezados = ["Id", "Código", "Nombre", "Estado"],
            Filas = filas,
            Totales = new Dictionary<string, string>
            {
                ["Registros"] = filas.Count.ToString()
            }
        };

        var archivo = await reportePdfService.GenerarReporteTabularAsync(reporte, ct);
        return Result<ArchivoGeneradoDto>.Success(archivo.ToDto(), "Reporte generado correctamente.");
    }

    /// <summary>Datos de muestra para validar el formato del PDF sin depender de la base de datos.</summary>
    private static IReadOnlyList<IReadOnlyList<string>> ObtenerFilasDemostracion(int cantidad)
    {
        var total = Math.Clamp(cantidad, 1, 25);

        return Enumerable.Range(1, total)
            .Select(indice => (IReadOnlyList<string>)
            [
                indice.ToString(),
                $"REC-{indice:D3}",
                $"Registro de muestra {indice}",
                indice % 2 == 0 ? "Inactivo" : "Activo"
            ])
            .ToList();
    }
}

/// <summary>
/// Valida y almacena una imagen enviada en Base64.
/// </summary>
public sealed class GuardarImagenUseCase(IImagenProcesadorService procesador)
{
    public async Task<Result<ImagenAlmacenadaDto>> ExecuteAsync(
        GuardarImagenDto request,
        CancellationToken ct = default)
    {
        var result = await procesador.ProcesarYGuardarBase64Async(
            request.ImagenBase64,
            request.SubCarpeta,
            nameof(request.ImagenBase64),
            ct);

        return result.IsSuccess && result.Data is not null
            ? Result<ImagenAlmacenadaDto>.Success(result.Data.ToDto(), result.Message)
            : Result<ImagenAlmacenadaDto>.Failure(result.Message, result.ErrorCode, result.Errors);
    }
}

/// <summary>
/// Difunde un evento por el canal de tiempo real (SignalR).
/// </summary>
public sealed class NotificarEventoUseCase(INotificacionTiempoRealNotifier notifier)
{
    public async Task<Result> ExecuteAsync(
        NotificarEventoDto request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Evento))
        {
            return Result.Failure(
                "El nombre del evento es obligatorio.",
                "val_required_field",
                ["El campo Evento no puede estar vacío."]);
        }

        await notifier.NotificarAsync(
            new NotificacionEvento
            {
                Evento = request.Evento.Trim(),
                Grupo = string.IsNullOrWhiteSpace(request.Grupo) ? null : request.Grupo.Trim(),
                Mensaje = request.Mensaje,
                Payload = new { request.Mensaje }
            },
            ct);

        return Result.Success("Evento notificado correctamente.");
    }
}
