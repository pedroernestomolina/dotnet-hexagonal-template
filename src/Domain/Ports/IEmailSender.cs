using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de envío de correo genérico. Implementado por adaptadores de infraestructura
/// (por defecto Resend vía HttpClient).
/// </summary>
public interface IEmailSender
{
    Task<Result> EnviarAsync(MensajeCorreo mensaje, CancellationToken ct = default);
}
