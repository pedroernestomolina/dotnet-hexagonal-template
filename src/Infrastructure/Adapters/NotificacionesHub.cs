using Domain.Models;
using Domain.Ports;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Adapters;

/// <summary>
/// Hub base de notificaciones en tiempo real. Se mapea en Program.cs en /hub/notificaciones.
/// Los clientes pueden unirse a grupos para recibir solo los eventos que les interesan.
/// </summary>
public sealed class NotificacionesHub(ILogger<NotificacionesHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("Cliente conectado al hub {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation("Cliente desconectado del hub {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task UnirseAGrupo(string grupo)
    {
        if (string.IsNullOrWhiteSpace(grupo))
        {
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, grupo);
        logger.LogInformation(
            "Conexión {ConnectionId} agregada al grupo {Grupo}",
            Context.ConnectionId,
            grupo);
    }

    public async Task SalirDeGrupo(string grupo)
    {
        if (string.IsNullOrWhiteSpace(grupo))
        {
            return;
        }

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, grupo);
    }
}

/// <summary>
/// Implementación del puerto de notificaciones sobre SignalR.
/// </summary>
public sealed class SignalRNotificacionNotifier(
    IHubContext<NotificacionesHub> hubContext,
    ILogger<SignalRNotificacionNotifier> logger) : INotificacionTiempoRealNotifier
{
    public async Task NotificarAsync(NotificacionEvento evento, CancellationToken ct = default)
    {
        var payload = new
        {
            evento.Evento,
            evento.Mensaje,
            evento.Payload,
            evento.OcurrioEnUtc
        };

        if (string.IsNullOrWhiteSpace(evento.Grupo))
        {
            await hubContext.Clients.All.SendAsync(evento.Evento, payload, ct);
        }
        else
        {
            await hubContext.Clients.Group(evento.Grupo).SendAsync(evento.Evento, payload, ct);
        }

        logger.LogInformation(
            "Evento {Evento} difundido al grupo {Grupo}",
            evento.Evento,
            evento.Grupo ?? "todos");
    }
}
