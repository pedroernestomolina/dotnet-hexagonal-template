namespace Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta crear un recurso que viola una restricción de unicidad.
/// Mapea a HTTP 409.
/// </summary>
public sealed class RecursoDuplicadoException(
    string recurso,
    string campoDuplicado,
    IReadOnlyList<string>? errors = null)
    : DomainException($"Ya existe {recurso} con el mismo valor de {campoDuplicado}.", errors)
{
    public override string ErrorCode => "biz_duplicated";

    public override int HttpStatusCode => 409;
}
