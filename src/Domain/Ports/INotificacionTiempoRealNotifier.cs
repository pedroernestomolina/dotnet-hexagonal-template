using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de notificaciones en tiempo real. La implementación por defecto usa SignalR
/// sobre el hub expuesto en /hub/notificaciones.
/// </summary>
public interface INotificacionTiempoRealNotifier
{
    Task NotificarAsync(NotificacionEvento evento, CancellationToken ct = default);
}
