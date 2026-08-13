namespace Domain.Models;

/// <summary>
/// Filtro base de paginación. Los filtros concretos de cada módulo heredan de esta clase
/// y agregan sus propios criterios de búsqueda.
/// </summary>
public abstract class PaginacionFiltro
{
    public const int RegistrosPorPaginaMaximo = 200;
    public const int RegistrosPorPaginaDefecto = 10;

    private readonly int _pagina = 1;
    private readonly int _registrosPorPagina = RegistrosPorPaginaDefecto;

    public int Pagina
    {
        get => _pagina;
        init => _pagina = value < 1 ? 1 : value;
    }

    public int RegistrosPorPagina
    {
        get => _registrosPorPagina;
        init => _registrosPorPagina = value switch
        {
            < 1 => RegistrosPorPaginaDefecto,
            > RegistrosPorPaginaMaximo => RegistrosPorPaginaMaximo,
            _ => value
        };
    }

    public string? TextoBusqueda { get; init; }

    public int Offset => (Pagina - 1) * RegistrosPorPagina;
}
