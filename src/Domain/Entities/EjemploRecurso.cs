namespace Domain.Entities;

/// <summary>
/// Entidad de ejemplo del módulo demostrativo. Sirve como plantilla para nuevas entidades:
/// sealed class con propiedades { get; init; } (entidad de lectura inmutable).
/// Elimine este archivo cuando implemente su propio dominio.
/// </summary>
public sealed class EjemploRecurso
{
    public long Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public bool Activo { get; init; }
    public DateTime CreadoEl { get; init; }
    public DateTime? ActualizadoEl { get; init; }
}
