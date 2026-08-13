namespace Domain.Models;

/// <summary>
/// Resultado de una operación de aplicación que retorna datos.
/// Regla: los servicios de aplicación DEBEN retornar Result&lt;T&gt; en lugar de null,
/// tuplas o excepciones para errores de negocio esperados.
/// </summary>
public sealed class Result<T>
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? ErrorCode { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];
    public T? Data { get; init; }

    public static Result<T> Success(T data, string message = "Operacion exitosa")
    {
        return new Result<T>
        {
            IsSuccess = true,
            Message = message,
            Data = data,
            Errors = []
        };
    }

    public static Result<T> Failure(
        string message,
        string? errorCode = null,
        IReadOnlyList<string>? errors = null)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Message = message,
            ErrorCode = errorCode,
            Errors = errors ?? []
        };
    }
}
