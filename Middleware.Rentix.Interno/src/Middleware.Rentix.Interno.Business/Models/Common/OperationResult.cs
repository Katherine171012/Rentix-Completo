namespace Middleware.Rentix.Interno.Business.Models.Common;

public class OperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IReadOnlyCollection<string> Errors { get; set; } = Array.Empty<string>();
}
