namespace Domain.Exceptions;

/// <summary>
/// Se lanza cuando falta una clave de configuración obligatoria
/// (por ejemplo una variable de entorno o una sección de appsettings).
/// Mapea a HTTP 500 porque es un error de despliegue, no del cliente.
/// </summary>
public sealed class ConfiguracionFaltanteException(string claveConfiguracion)
    : DomainException($"Falta configurar '{claveConfiguracion}'.")
{
    public override string ErrorCode => "sys_missing_configuration";

    public override int HttpStatusCode => 500;

    public string ClaveConfiguracion { get; } = claveConfiguracion;
}
