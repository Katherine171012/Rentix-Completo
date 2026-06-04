using System;
using System.Collections.Generic;

namespace MicroservicioAutosBusiness.Exceptions
{
    public class ValidationException : BusinessException
    {
        public IReadOnlyCollection<string> Errors { get; }

        public ValidationException(string message, IEnumerable<string>? errors = null) : base(message)
        {
            Errors = (errors != null) ? new List<string>(errors).AsReadOnly() : new List<string>().AsReadOnly();
        }
    }
}
