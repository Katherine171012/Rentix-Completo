namespace MicroservicioAutosApi.Models.Common
{
    public class ApiErrorResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public IReadOnlyCollection<string> Errors { get; set; }

        public ApiErrorResponse(string message, IReadOnlyCollection<string>? errors = null)
        {
            Success = false;
            Message = message;
            Errors = errors ?? Array.Empty<string>();
        }
    }
}
