using System;

namespace MicroservicioAutosBusiness.Exceptions
{
    public class UnauthorizedBusinessException : BusinessException
    {
        public UnauthorizedBusinessException(string message) : base(message)
        {
        }
    }
}
