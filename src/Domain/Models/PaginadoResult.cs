namespace Domain.Models;

/// <summary>
/// Envoltorio genérico de resultados paginados devuelto por los repositorios.
/// </summary>
public sealed class PaginadoResult<T>
{
    public int Pagina { get; init; } = 1;
    public int RegistrosPorPagina { get; init; }
    public int TotalRegistros { get; init; }
    public int TotalPaginas { get; init; }
    public IReadOnlyList<T> Items { get; init; } = [];

    public static PaginadoResult<T> Crear(
        IReadOnlyList<T> items,
        int totalRegistros,
        int pagina,
        int registrosPorPagina)
    {
        var totalPaginas = totalRegistros == 0 || registrosPorPagina <= 0
            ? 0
            : (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);

        return new PaginadoResult<T>
        {
            Items = items,
            TotalRegistros = totalRegistros,
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina,
            TotalPaginas = totalPaginas
        };
    }

    public static PaginadoResult<T> Vacio(int pagina, int registrosPorPagina)
        => Crear([], 0, pagina, registrosPorPagina);
}
