using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

/// <summary>
/// DTOs del módulo de ejemplo. Patrón a seguir:
/// - Request de entrada: sealed class con { get; set; } (necesario para deserializar) + DataAnnotations.
/// - Response: sealed record con { get; init; } (inmutable).
/// </summary>
public sealed class CrearEjemploRecursoDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(30, ErrorMessage = "El código admite máximo 30 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El nombre admite máximo 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La descripción admite máximo 500 caracteres.")]
    public string? Descripcion { get; set; }
}

public sealed class EditarEjemploRecursoDto
{
    [Range(1, long.MaxValue, ErrorMessage = "El Id debe ser mayor a 0.")]
    public long Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El nombre admite máximo 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La descripción admite máximo 500 caracteres.")]
    public string? Descripcion { get; set; }
}

public sealed class CambiarEstadoEjemploRecursoDto
{
    [Range(1, long.MaxValue, ErrorMessage = "El Id debe ser mayor a 0.")]
    public long Id { get; set; }

    public bool Activo { get; set; }
}

public sealed class ObtenerEjemploRecursoDto
{
    [Range(1, long.MaxValue, ErrorMessage = "El Id debe ser mayor a 0.")]
    public long Id { get; set; }
}

public sealed class ListarEjemploRecursoDto : PaginadoRequestDto
{
    public bool? Activo { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
}

public sealed record EjemploRecursoResponseDto
{
    public long Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public bool Activo { get; init; }
    public DateTime CreadoEl { get; init; }
    public DateTime? ActualizadoEl { get; init; }
}
