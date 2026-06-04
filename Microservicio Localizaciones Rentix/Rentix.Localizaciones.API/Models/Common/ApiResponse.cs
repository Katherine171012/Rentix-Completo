namespace Rentix.Localizaciones.API.Models.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public IReadOnlyCollection<string> Errors { get; set; } = Array.Empty<string>();

    public static ApiResponse<T> SuccessResponse(T data, string message = "Operacion exitosa") =>
        new()
        {
            Success = true,
            Message = message,
            Data = data,
            Errors = Array.Empty<string>()
        };

    public static ApiResponse<T> ErrorResponse(string message, IReadOnlyCollection<string>? errors = null) =>
        new()
        {
            Success = false,
            Message = message,
            Data = default,
            Errors = errors ?? Array.Empty<string>()
        };
}
