using Domain.Models;

namespace Application.DTOs;

/// <summary>
/// Envoltorio de paginación reutilizable para respuestas de la API.
/// Se construye desde <see cref="PaginadoResult{T}"/> del dominio.
/// </summary>
public sealed record PaginadoDto<T>(
    int Pagina,
    int RegistrosPorPagina,
    int TotalRegistros,
    int TotalPaginas,
    bool TienePaginaAnterior,
    bool TienePaginaSiguiente,
    IReadOnlyList<T> Items)
{
    public static PaginadoDto<T> Desde<TOrigen>(
        PaginadoResult<TOrigen> origen,
        Func<TOrigen, T> map)
    {
        return new PaginadoDto<T>(
            origen.Pagina,
            origen.RegistrosPorPagina,
            origen.TotalRegistros,
            origen.TotalPaginas,
            origen.Pagina > 1,
            origen.Pagina < origen.TotalPaginas,
            origen.Items.Select(map).ToList());
    }
}

/// <summary>
/// DTO base de entrada para solicitudes paginadas.
/// Los request de entrada pueden usar { get; set; } para permitir la deserialización.
/// </summary>
public abstract class PaginadoRequestDto
{
    public int Pagina { get; set; } = 1;
    public int RegistrosPorPagina { get; set; } = PaginacionFiltro.RegistrosPorPaginaDefecto;
    public string? TextoBusqueda { get; set; }
}
