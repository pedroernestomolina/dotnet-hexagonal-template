using System.Net.Http.Headers;
using System.Net.Http.Json;
using Domain.Exceptions;
using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Adapters;

/// <summary>
/// Adaptador de correo sobre la API HTTP de Resend.
/// Implementa el envío genérico y el caso de uso preconstruido de recuperación de clave.
///
/// Configuración requerida (appsettings o variables de entorno Resend__*):
///   Resend:ApiKey, Resend:FromEmail, Resend:FromName (opcional)
/// </summary>
public sealed class ResendEmailSender(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<ResendEmailSender> logger) : IEmailSender, IPasswordRecoveryEmailSender
{
    public const string HttpClientName = "Resend";

    public async Task<Result> EnviarAsync(MensajeCorreo mensaje, CancellationToken ct = default)
    {
        if (mensaje.Destinatarios.Count == 0)
        {
            return Result.Failure(
                "Debe indicar al menos un destinatario.",
                "val_required_field",
                ["El campo Destinatarios no puede estar vacío."]);
        }

        var apiKey = configuration["Resend:ApiKey"];
        var fromEmail = configuration["Resend:FromEmail"];
        var fromName = configuration["Resend:FromName"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ConfiguracionFaltanteException("Resend:ApiKey");
        }

        if (string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new ConfiguracionFaltanteException("Resend:FromEmail");
        }

        var from = string.IsNullOrWhiteSpace(fromName) ? fromEmail : $"{fromName} <{fromEmail}>";
        var payload = new
        {
            from,
            to = mensaje.Destinatarios,
            bcc = mensaje.CopiaOculta.Count > 0 ? mensaje.CopiaOculta : null,
            subject = mensaje.Asunto,
            html = mensaje.CuerpoHtml,
            text = mensaje.CuerpoTexto
        };

        var client = httpClientFactory.CreateClient(HttpClientName);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/emails")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        using var response = await client.SendAsync(request, ct);
        if (response.IsSuccessStatusCode)
        {
            logger.LogInformation(
                "Correo enviado correctamente. Asunto {Asunto}, Destinatarios {CantidadDestinatarios}",
                mensaje.Asunto,
                mensaje.Destinatarios.Count);

            return Result.Success("Correo enviado correctamente.");
        }

        var cuerpoError = await response.Content.ReadAsStringAsync(ct);
        logger.LogError(
            "Error enviando correo con Resend. Status {StatusCode}. Detalle {DetalleError}",
            (int)response.StatusCode,
            cuerpoError);

        return Result.Failure(
            "No se pudo enviar el correo.",
            "sys_email_send_failed",
            [$"El proveedor respondió {(int)response.StatusCode}."]);
    }

    public Task<Result> EnviarOtpRecuperacionAsync(
        string correoDestino,
        string nombreDestinatario,
        string otp,
        DateTime expiraEnUtc,
        CancellationToken ct = default)
    {
        var mensaje = new MensajeCorreo
        {
            Destinatarios = [correoDestino],
            Asunto = "Código de verificación para recuperar tu contraseña",
            CuerpoHtml = ConstruirHtmlRecuperacion(nombreDestinatario, otp, expiraEnUtc),
            CuerpoTexto = $"Tu código de verificación es {otp}. Vence el {expiraEnUtc:dd/MM/yyyy HH:mm} UTC."
        };

        return EnviarAsync(mensaje, ct);
    }

    /// <summary>
    /// Plantilla HTML base para el correo de recuperación de clave.
    /// Personalice colores y textos según la identidad del proyecto.
    /// </summary>
    private static string ConstruirHtmlRecuperacion(
        string nombreDestinatario,
        string otp,
        DateTime expiraEnUtc)
    {
        var nombreSeguro = System.Net.WebUtility.HtmlEncode(
            string.IsNullOrWhiteSpace(nombreDestinatario) ? "usuario" : nombreDestinatario);
        var otpSeguro = System.Net.WebUtility.HtmlEncode(otp);
        var expiraLocal = expiraEnUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

        return $$"""
<!doctype html>
<html lang="es">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>Recuperación de contraseña</title>
</head>
<body style="margin:0;padding:0;background:#f4f6f8;font-family:Segoe UI,Arial,sans-serif;color:#1b1f24;">
  <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:#f4f6f8;padding:24px;">
    <tr>
      <td align="center">
        <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:560px;background:#ffffff;border-radius:10px;padding:24px;border:1px solid #e8ecf1;">
          <tr>
            <td>
              <h2 style="margin:0 0 12px 0;font-size:22px;color:#0f1720;">Recuperación de contraseña</h2>
              <p style="margin:0 0 14px 0;font-size:15px;line-height:1.5;">Hola {{nombreSeguro}},</p>
              <p style="margin:0 0 18px 0;font-size:15px;line-height:1.5;">Usa este código para continuar con el cambio de tu contraseña:</p>
              <div style="font-size:34px;letter-spacing:6px;font-weight:700;text-align:center;padding:14px 0;margin:0 0 18px 0;background:#f7fafc;border:1px dashed #c8d3df;border-radius:8px;color:#0b3157;">{{otpSeguro}}</div>
              <p style="margin:0 0 18px 0;font-size:14px;color:#4b5563;">Hora estimada de expiración: {{expiraLocal}}.</p>
              <p style="margin:0;font-size:13px;line-height:1.5;color:#6b7280;">Si no solicitaste este cambio, ignora este correo. Por seguridad, no compartas este código con nadie.</p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>
""";
    }
}
