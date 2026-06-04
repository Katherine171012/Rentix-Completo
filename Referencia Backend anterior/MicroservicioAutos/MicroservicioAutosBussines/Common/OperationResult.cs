using System.Collections.Generic;

namespace MicroservicioAutosBusiness.Common
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public IReadOnlyCollection<string> Errors { get; set; } = new List<string>().AsReadOnly();

        public static OperationResult Ok(string message)
        {
            return new OperationResult
            {
                Success = true,
                Message = message
            };
        }

        public static OperationResult Fail(string message, IReadOnlyCollection<string>? errors = null)
        {
            return new OperationResult
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>().AsReadOnly()
            };
        }
    }
}
