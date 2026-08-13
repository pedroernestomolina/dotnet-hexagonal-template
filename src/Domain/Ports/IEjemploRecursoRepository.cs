using Domain.Entities;
using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de persistencia del módulo de ejemplo.
/// El adaptador concreto DEBE llamarse MySqlEjemploRecursoRepository (prefijo MySql obligatorio).
/// Todos los métodos async reciben CancellationToken como último parámetro.
/// </summary>
public interface IEjemploRecursoRepository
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

    Task<PaginadoResult<EjemploRecurso>> ObtenerPaginadoAsync(
        EjemploRecursoFiltro filtro,
        CancellationToken ct = default);
}
