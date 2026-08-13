using Domain.Entities;
using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de servicio de aplicación del módulo de ejemplo.
/// Contiene validaciones de entrada y orquestación; la persistencia se delega al repositorio.
/// </summary>
public interface IEjemploRecursoService
{
    Task<Result<EjemploRecurso>> AgregarAsync(
        string codigo,
        string nombre,
        string? descripcion,
        CancellationToken ct = default);

    Task<Result<EjemploRecurso>> EditarAsync(
        long id,
        string nombre,
        string? descripcion,
        CancellationToken ct = default);

    Task<Result<EjemploRecurso>> CambiarEstadoAsync(
        long id,
        bool activo,
        CancellationToken ct = default);

    Task<Result<EjemploRecurso>> ObtenerPorIdAsync(long id, CancellationToken ct = default);

    Task<Result<PaginadoResult<EjemploRecurso>>> ListarPaginadoAsync(
        EjemploRecursoFiltro filtro,
        CancellationToken ct = default);
}
