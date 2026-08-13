namespace Domain.Exceptions;

/// <summary>
/// Se lanza cuando se viola una invariante de negocio que NO debería ocurrir
/// si la validación de entrada es correcta. Mapea a HTTP 422.
/// Para errores de negocio esperados usar Result&lt;T&gt;.Failure en lugar de esta excepción.
/// </summary>
public sealed class ReglaNegocioVioladaException(
    string message,
    string errorCode = "biz_rule_violated",
    IReadOnlyList<string>? errors = null)
    : DomainException(message, errors)
{
    public override string ErrorCode { get; } = errorCode;

    public override int HttpStatusCode => 422;
}
