namespace Domain.Exceptions;

/// <summary>
/// Se lanza cuando un recurso solicitado no existe. Mapea a HTTP 404.
/// </summary>
public sealed class RecursoNoEncontradoException(
    string recurso,
    object identificador,
    IReadOnlyList<string>? errors = null)
    : DomainException($"No se encontró {recurso} con identificador {identificador}.", errors)
{
    public override string ErrorCode => "res_not_found";

    public override int HttpStatusCode => 404;
}
