namespace MicroservicioAutosApi.Models.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public IReadOnlyCollection<string> Errors { get; set; } = Array.Empty<string>();

        public ApiResponse()
        {
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = "Operacion exitosa")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Errors = Array.Empty<string>()
            };
        }

        public static ApiResponse<T> ErrorResponse(string message, IReadOnlyCollection<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = errors ?? Array.Empty<string>()
            };
        }
    }
}
