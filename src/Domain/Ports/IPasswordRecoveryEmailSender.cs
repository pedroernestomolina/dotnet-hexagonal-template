using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Caso de uso común preconstruido: envío del código OTP para reseteo de clave.
/// La plantilla HTML vive en el adaptador de infraestructura.
/// </summary>
public interface IPasswordRecoveryEmailSender
{
    Task<Result> EnviarOtpRecuperacionAsync(
        string correoDestino,
        string nombreDestinatario,
        string otp,
        DateTime expiraEnUtc,
        CancellationToken ct = default);
}
