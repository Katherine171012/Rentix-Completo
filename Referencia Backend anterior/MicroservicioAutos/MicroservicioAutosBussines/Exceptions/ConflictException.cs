using System;

namespace MicroservicioAutosBusiness.Exceptions
{
    public class ConflictException : BusinessException
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}
