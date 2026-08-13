namespace Domain.Models;

/// <summary>
/// Evento a difundir por el canal de tiempo real (SignalR).
/// </summary>
public sealed class NotificacionEvento
{
    /// <summary>Nombre del método que escucha el cliente (por ejemplo "RecursoCreado").</summary>
    public string Evento { get; init; } = string.Empty;

    /// <summary>Grupo opcional de SignalR. Si es null, se difunde a todos los clientes.</summary>
    public string? Grupo { get; init; }

    public string Mensaje { get; init; } = string.Empty;

    public object? Payload { get; init; }

    public DateTime OcurrioEnUtc { get; init; } = DateTime.UtcNow;
}
