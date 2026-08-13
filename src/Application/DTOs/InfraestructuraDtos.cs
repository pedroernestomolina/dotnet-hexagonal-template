using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

// ── Recuperación de clave ────────────────────────────────────────────────────

public sealed class SolicitarRecuperacionClaveDto
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Correo { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? NombreDestinatario { get; set; }
}

public sealed record SolicitudRecuperacionClaveResponseDto
{
    public string Correo { get; init; } = string.Empty;
    public DateTime ExpiraEnUtc { get; init; }
    public int VigenciaMinutos { get; init; }
}

// ── Reportes PDF ─────────────────────────────────────────────────────────────

public sealed class GenerarReporteEjemploDto : PaginadoRequestDto
{
    [MaxLength(150)]
    public string? Titulo { get; set; }

    public bool? Activo { get; set; }
}

public sealed record ArchivoGeneradoDto
{
    public string NombreArchivo { get; init; } = string.Empty;
    public string MimeType { get; init; } = string.Empty;
    public string Base64 { get; init; } = string.Empty;
    public int TamanoBytes { get; init; }
}

// ── Imágenes ─────────────────────────────────────────────────────────────────

public sealed class GuardarImagenDto
{
    /// <summary>Acepta Base64 puro o data URL (data:image/jpeg;base64,...).</summary>
    [Required(ErrorMessage = "La imagen en Base64 es obligatoria.")]
    public string ImagenBase64 { get; set; } = string.Empty;

    /// <summary>Subcarpeta destino dentro de upload/ (por ejemplo "banner").</summary>
    [MaxLength(50)]
    public string SubCarpeta { get; set; } = "general";
}

public sealed record ImagenAlmacenadaDto
{
    public string NombreArchivo { get; init; } = string.Empty;
    public string RutaRelativa { get; init; } = string.Empty;
    public string UrlPublica { get; init; } = string.Empty;
    public string MimeType { get; init; } = string.Empty;
    public int TamanoBytes { get; init; }
}

// ── Notificaciones en tiempo real ────────────────────────────────────────────

public sealed class NotificarEventoDto
{
    [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
    [MaxLength(80)]
    public string Evento { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Grupo { get; set; }

    [MaxLength(500)]
    public string Mensaje { get; set; } = string.Empty;
}
