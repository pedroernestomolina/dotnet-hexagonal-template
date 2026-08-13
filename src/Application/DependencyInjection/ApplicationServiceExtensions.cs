using Application.Services;
using Application.UseCase;
using Domain.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection;

/// <summary>
/// Punto único de registro de la capa de Aplicación.
/// REGLA: todo nuevo servicio de aplicación y todo nuevo caso de uso DEBE registrarse aquí.
/// </summary>
public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // ── Servicios transversales ────────────────────────────────────────────
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IRecuperacionClaveService, RecuperacionClaveService>();
        services.AddScoped<IImagenProcesadorService, ImagenProcesadorService>();

        //#if (incluirModuloEjemplo)
        // ── Servicios del módulo de ejemplo ───────────────────────────────────
        services.AddScoped<IEjemploRecursoService, EjemploRecursoService>();

        // ── Casos de uso del módulo de ejemplo ────────────────────────────────
        services.AddScoped<AgregarEjemploRecursoUseCase>();
        services.AddScoped<EditarEjemploRecursoUseCase>();
        services.AddScoped<CambiarEstadoEjemploRecursoUseCase>();
        services.AddScoped<ObtenerEjemploRecursoUseCase>();
        services.AddScoped<ListarEjemploRecursoUseCase>();
        //#endif

        // ── Casos de uso de infraestructura lista para usar ───────────────────
        services.AddScoped<SolicitarRecuperacionClaveUseCase>();
        services.AddScoped<GenerarReporteEjemploPdfUseCase>();
        services.AddScoped<GuardarImagenUseCase>();
        services.AddScoped<NotificarEventoUseCase>();

        return services;
    }
}
