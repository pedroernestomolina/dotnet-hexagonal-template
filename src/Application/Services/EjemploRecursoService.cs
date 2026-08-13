using Domain.Entities;
using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Servicio de aplicación de referencia. Muestra el patrón obligatorio:
/// - sealed class con primary constructor
/// - ILogger&lt;T&gt; inyectado por constructor
/// - validaciones de entrada devolviendo Result&lt;T&gt;.Failure (no excepciones)
/// - CancellationToken propagado al repositorio
/// </summary>
public sealed class EjemploRecursoService(
    IEjemploRecursoRepository repository,
    ILogger<EjemploRecursoService> logger) : IEjemploRecursoService
{
    public async Task<Result<EjemploRecurso>> AgregarAsync(
        string codigo,
        string nombre,
        string? descripcion,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return Result<EjemploRecurso>.Failure(
                "El código del recurso es obligatorio.",
                "val_ejemplo_codigo_requerido",
                ["El campo Codigo no puede estar vacío."]);
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            return Result<EjemploRecurso>.Failure(
                "El nombre del recurso es obligatorio.",
                "val_ejemplo_nombre_requerido",
                ["El campo Nombre no puede estar vacío."]);
        }

        logger.LogInformation("Creando recurso de ejemplo con código {Codigo}", codigo);
        var result = await repository.AgregarAsync(codigo.Trim(), nombre.Trim(), descripcion?.Trim(), ct);

        if (result.IsSuccess)
        {
            logger.LogInformation("Recurso de ejemplo {IdRecurso} creado", result.Data!.Id);
        }
        else
        {
            logger.LogWarning(
                "No se pudo crear el recurso de ejemplo {Codigo}. ErrorCode: {ErrorCode}",
                codigo,
                result.ErrorCode ?? "sin_codigo");
        }

        return result;
    }

    public async Task<Result<EjemploRecurso>> EditarAsync(
        long id,
        string nombre,
        string? descripcion,
        CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return Result<EjemploRecurso>.Failure(
                "El identificador del recurso no es válido.",
                "val_ejemplo_id_invalido",
                ["El campo Id debe ser mayor a 0."]);
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            return Result<EjemploRecurso>.Failure(
                "El nombre del recurso es obligatorio.",
                "val_ejemplo_nombre_requerido",
                ["El campo Nombre no puede estar vacío."]);
        }

        logger.LogInformation("Editando recurso de ejemplo {IdRecurso}", id);
        var result = await repository.EditarAsync(id, nombre.Trim(), descripcion?.Trim(), ct);

        if (!result.IsSuccess)
        {
            logger.LogWarning(
                "No se pudo editar el recurso de ejemplo {IdRecurso}. ErrorCode: {ErrorCode}",
                id,
                result.ErrorCode ?? "sin_codigo");
        }

        return result;
    }

    public async Task<Result<EjemploRecurso>> CambiarEstadoAsync(
        long id,
        bool activo,
        CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return Result<EjemploRecurso>.Failure(
                "El identificador del recurso no es válido.",
                "val_ejemplo_id_invalido",
                ["El campo Id debe ser mayor a 0."]);
        }

        logger.LogInformation(
            "Cambiando estado del recurso de ejemplo {IdRecurso} a {Activo}",
            id,
            activo);

        return await repository.CambiarEstadoAsync(id, activo, ct);
    }

    public async Task<Result<EjemploRecurso>> ObtenerPorIdAsync(long id, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return Result<EjemploRecurso>.Failure(
                "El identificador del recurso no es válido.",
                "val_ejemplo_id_invalido",
                ["El campo Id debe ser mayor a 0."]);
        }

        return await repository.ObtenerPorIdAsync(id, ct);
    }

    public async Task<Result<PaginadoResult<EjemploRecurso>>> ListarPaginadoAsync(
        EjemploRecursoFiltro filtro,
        CancellationToken ct = default)
    {
        if (filtro.FechaDesde.HasValue
            && filtro.FechaHasta.HasValue
            && filtro.FechaDesde > filtro.FechaHasta)
        {
            return Result<PaginadoResult<EjemploRecurso>>.Failure(
                "El rango de fechas no es válido.",
                "val_invalid_filter",
                ["FechaDesde no puede ser mayor que FechaHasta."]);
        }

        logger.LogInformation(
            "Listando recursos de ejemplo. Pagina {Pagina}, Tamaño {Tamano}",
            filtro.Pagina,
            filtro.RegistrosPorPagina);

        var paginado = await repository.ObtenerPaginadoAsync(filtro, ct);
        return Result<PaginadoResult<EjemploRecurso>>.Success(
            paginado,
            "Listado obtenido correctamente.");
    }
}
