namespace API.Models;

/// <summary>
/// Contrato único de respuesta de la API. Todo endpoint devuelve esta envoltura
/// para que el frontend tenga una forma estable de leer datos y errores.
///
/// Forma JSON (camelCase):
/// {
///   "success": true,
///   "message": "Operacion Exitosa",
///   "errorCode": null,
///   "data": { ... },
///   "errors": []
/// }
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? ErrorCode { get; init; }
    public T? Data { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];

    public static ApiResponse<T> SuccessResponse(T data, string message = "Operacion Exitosa")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Errors = []
        };
    }

    public static ApiResponse<T> ErrorResponse(
        string message,
        IReadOnlyList<string>? errors = null,
        string? errorCode = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            ErrorCode = errorCode,
            Data = default,
            Errors = errors ?? []
        };
    }
}
