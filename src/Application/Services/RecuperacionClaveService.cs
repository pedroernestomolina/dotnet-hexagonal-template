using System.Security.Cryptography;
using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Caso de uso común preconstruido: solicitud de reseteo de clave mediante OTP.
///
/// PENDIENTE DE NEGOCIO en cada proyecto nuevo:
/// 1. Validar que el correo exista en su tabla de usuarios/clientes.
/// 2. Persistir el OTP (hash + expiración) en su repositorio.
/// 3. Verificar el OTP y actualizar la clave con IPasswordHasher.
/// El envío del correo y la generación segura del OTP ya están resueltos aquí.
/// </summary>
public sealed class RecuperacionClaveService(
    IPasswordRecoveryEmailSender emailSender,
    IConfiguration configuration,
    ILogger<RecuperacionClaveService> logger) : IRecuperacionClaveService
{
    private const int VigenciaMinutosDefecto = 10;
    private const int LongitudOtp = 6;

    public async Task<Result<SolicitudRecuperacionClave>> SolicitarAsync(
        string correo,
        string? nombreDestinatario,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(correo))
        {
            return Result<SolicitudRecuperacionClave>.Failure(
                "El correo es obligatorio.",
                "val_required_field",
                ["El campo Correo no puede estar vacío."]);
        }

        var vigenciaMinutos = int.TryParse(configuration["Auth:OtpVigenciaMinutos"], out var minutosConfigurados)
            && minutosConfigurados > 0
                ? minutosConfigurados
                : VigenciaMinutosDefecto;
        var expiraEnUtc = DateTime.UtcNow.AddMinutes(vigenciaMinutos);
        var otp = GenerarOtp();

        var envio = await emailSender.EnviarOtpRecuperacionAsync(
            correo.Trim(),
            string.IsNullOrWhiteSpace(nombreDestinatario) ? "usuario" : nombreDestinatario.Trim(),
            otp,
            expiraEnUtc,
            ct);

        if (!envio.IsSuccess)
        {
            logger.LogWarning(
                "No se pudo enviar el OTP de recuperación. ErrorCode: {ErrorCode}",
                envio.ErrorCode ?? "sin_codigo");

            return Result<SolicitudRecuperacionClave>.Failure(
                envio.Message,
                envio.ErrorCode,
                envio.Errors);
        }

        logger.LogInformation(
            "OTP de recuperación enviado. Vigencia {VigenciaMinutos} minutos",
            vigenciaMinutos);

        return Result<SolicitudRecuperacionClave>.Success(
            new SolicitudRecuperacionClave
            {
                Correo = correo.Trim(),
                ExpiraEnUtc = expiraEnUtc,
                VigenciaMinutos = vigenciaMinutos
            },
            "Si el correo existe, recibirá un código de verificación.");
    }

    /// <summary>Genera un OTP numérico criptográficamente seguro.</summary>
    private static string GenerarOtp()
    {
        var digitos = new char[LongitudOtp];
        for (var i = 0; i < LongitudOtp; i++)
        {
            digitos[i] = (char)('0' + RandomNumberGenerator.GetInt32(0, 10));
        }

        return new string(digitos);
    }
}
