using System;

namespace MicroservicioAutosBusiness.Exceptions
{
    public class NotFoundException : BusinessException
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
