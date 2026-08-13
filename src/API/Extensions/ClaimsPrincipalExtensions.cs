using System.Security.Claims;

namespace API.Extensions;

/// <summary>
/// Helpers centralizados de lectura de claims.
/// REGLA: NO duplicar la extracción/validación de claims en cada endpoint;
/// toda lógica reutilizable de claims vive aquí.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public const string ClaimIdUsuario = "IdUsuario";
    public const string ClaimNombreRol = "NombreRol";
    public const string ClaimIdRol = "IdRol";

    public static bool TryGetRequiredUserId(this ClaimsPrincipal user, out long userId)
    {
        userId = 0;

        var valor = user.FindFirst(ClaimIdUsuario)?.Value
            ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return long.TryParse(valor, out userId) && userId > 0;
    }

    public static long? GetUserIdOrNull(this ClaimsPrincipal user)
        => user.TryGetRequiredUserId(out var userId) ? userId : null;

    public static string? GetNombreRol(this ClaimsPrincipal user)
        => user.FindFirst(ClaimNombreRol)?.Value;

    public static long? GetIdRol(this ClaimsPrincipal user)
    {
        var valor = user.FindFirst(ClaimIdRol)?.Value ?? user.FindFirst(ClaimTypes.Role)?.Value;
        return long.TryParse(valor, out var idRol) ? idRol : null;
    }

    public static bool TieneRol(this ClaimsPrincipal user, string nombreRol)
        => string.Equals(user.GetNombreRol(), nombreRol, StringComparison.OrdinalIgnoreCase);
}
