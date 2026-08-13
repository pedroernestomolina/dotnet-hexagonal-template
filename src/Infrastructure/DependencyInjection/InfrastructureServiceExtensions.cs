using Domain.Ports;
using Infrastructure.Adapters;
using Infrastructure.Factory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

/// <summary>
/// Punto único de registro de la capa de Infraestructura.
/// REGLA: todo nuevo adaptador (repositorio, proveedor externo, notificador) DEBE registrarse aquí.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Clientes HTTP con nombre ──────────────────────────────────────────
        services.AddHttpClient(ResendEmailSender.HttpClientName, client =>
        {
            client.BaseAddress = new Uri("https://api.resend.com");
            client.Timeout = TimeSpan.FromSeconds(15);
        });

        // ── Acceso a datos ────────────────────────────────────────────────────
        // Singleton: la fábrica no mantiene estado, solo la cadena de conexión.
        services.AddSingleton<IDbConnectionFactory>(_ => new MySqlConnectionFactory(configuration));

        //#if (incluirModuloEjemplo)
        // ── Repositorios (prefijo MySql obligatorio) ──────────────────────────
        services.AddScoped<IEjemploRecursoRepository, MySqlEjemploRecursoRepository>();
        //#endif

        // ── Servicios de infraestructura listos para usar ─────────────────────
        services.AddScoped<ResendEmailSender>();
        services.AddScoped<IEmailSender>(sp => sp.GetRequiredService<ResendEmailSender>());
        services.AddScoped<IPasswordRecoveryEmailSender>(sp => sp.GetRequiredService<ResendEmailSender>());
        services.AddScoped<IReportePdfService, QuestPdfReportePdfService>();
        services.AddScoped<IImagenStorageService, LocalFileImagenStorageService>();
        services.AddScoped<INotificacionTiempoRealNotifier, SignalRNotificacionNotifier>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
