using Application.DTOs;

namespace Application.Validators;

/// <summary>
/// Validaciones complejas o condicionales que no se cubren con DataAnnotations.
/// Patrón: clase estática que retorna la lista de errores encontrados.
/// Las validaciones simples (Required, MaxLength, Range) van en el DTO con DataAnnotations.
/// </summary>
public static class EjemploRecursoValidator
{
    private static readonly char[] SeparadoresNoPermitidos = [' ', '\t', '\n'];

    public static IReadOnlyList<string> Validar(CrearEjemploRecursoDto request)
    {
        var errores = new List<string>();

        if (!string.IsNullOrWhiteSpace(request.Codigo)
            && request.Codigo.IndexOfAny(SeparadoresNoPermitidos) >= 0)
        {
            errores.Add("El código no debe contener espacios ni saltos de línea.");
        }

        if (!string.IsNullOrWhiteSpace(request.Codigo)
            && !request.Codigo.All(c => char.IsLetterOrDigit(c) || c is '-' or '_'))
        {
            errores.Add("El código solo admite letras, números, guion y guion bajo.");
        }

        if (!string.IsNullOrWhiteSpace(request.Descripcion)
            && request.Descripcion.Trim().Length < 3)
        {
            errores.Add("La descripción, si se envía, debe tener al menos 3 caracteres.");
        }

        return errores;
    }

    public static IReadOnlyList<string> Validar(ListarEjemploRecursoDto request)
    {
        var errores = new List<string>();

        if (request.FechaDesde.HasValue
            && request.FechaHasta.HasValue
            && request.FechaDesde > request.FechaHasta)
        {
            errores.Add("FechaDesde no puede ser mayor que FechaHasta.");
        }

        return errores;
    }
}
