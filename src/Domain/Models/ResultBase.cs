namespace Domain.Models;

/// <summary>
/// Resultado no genérico para operaciones que solo indican éxito o fallo.
/// </summary>
public sealed class Result
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? ErrorCode { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];

    public static Result Success(string message = "Operacion exitosa")
    {
        return new Result
        {
            IsSuccess = true,
            Message = message,
            Errors = []
        };
    }

    public static Result Failure(
        string message,
        string? errorCode = null,
        IReadOnlyList<string>? errors = null)
    {
        return new Result
        {
            IsSuccess = false,
            Message = message,
            ErrorCode = errorCode,
            Errors = errors ?? []
        };
    }
}
