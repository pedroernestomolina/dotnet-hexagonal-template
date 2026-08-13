using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Servicio de recuperación de clave: genera el OTP, define su vigencia
/// y delega el envío al puerto de correo.
/// </summary>
public interface IRecuperacionClaveService
{
    Task<Result<SolicitudRecuperacionClave>> SolicitarAsync(
        string correo,
        string? nombreDestinatario,
        CancellationToken ct = default);
}

/// <summary>
/// Datos de la solicitud de recuperación generada.
/// El OTP no se expone al cliente: solo se informa la vigencia.
/// </summary>
public sealed class SolicitudRecuperacionClave
{
    public string Correo { get; init; } = string.Empty;
    public DateTime ExpiraEnUtc { get; init; }
    public int VigenciaMinutos { get; init; }
}
