namespace Domain.Models;

/// <summary>
/// Filtro paginado del módulo de ejemplo. Hereda los límites y el Offset
/// de <see cref="PaginacionFiltro"/> y agrega criterios propios.
/// </summary>
public sealed class EjemploRecursoFiltro : PaginacionFiltro
{
    public bool? Activo { get; init; }
    public DateTime? FechaDesde { get; init; }
    public DateTime? FechaHasta { get; init; }
}
