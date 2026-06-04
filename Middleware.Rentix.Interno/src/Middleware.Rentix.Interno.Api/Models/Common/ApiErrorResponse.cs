namespace Middleware.Rentix.Interno.Api.Models.Common;

public class ApiErrorResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IReadOnlyCollection<string> Errors { get; set; } = Array.Empty<string>();

    public ApiErrorResponse() { }

    public ApiErrorResponse(string message, IReadOnlyCollection<string>? errors = null)
    {
        Success = false;
        Message = message;
        Errors = errors ?? Array.Empty<string>();
    }
}
