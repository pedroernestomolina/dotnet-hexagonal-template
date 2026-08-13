namespace Domain.Models;

/// <summary>
/// Definición genérica de un reporte tabular para generación de PDF.
/// Permite emitir reportes sin acoplar el dominio a la librería de PDF.
/// </summary>
public sealed class ReporteTabular
{
    public string Titulo { get; init; } = string.Empty;
    public string? Subtitulo { get; init; }
    public string? PieDePagina { get; init; }
    public IReadOnlyList<string> Encabezados { get; init; } = [];
    public IReadOnlyList<IReadOnlyList<string>> Filas { get; init; } = [];
    public IReadOnlyDictionary<string, string> Totales { get; init; } =
        new Dictionary<string, string>();
}
