using System;

namespace MicroservicioAutosBusiness.Exceptions
{
    public class ForbiddenBusinessException : BusinessException
    {
        public ForbiddenBusinessException(string message) : base(message)
        {
        }
    }
}
