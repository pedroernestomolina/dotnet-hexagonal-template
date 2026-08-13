using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de emisión de tokens JWT. Recibe los claims ya resueltos por la capa de aplicación.
/// </summary>
public interface IJwtTokenGenerator
{
    TokenGenerado Generar(
        IReadOnlyDictionary<string, string> claims,
        TimeSpan? duracion = null);
}
