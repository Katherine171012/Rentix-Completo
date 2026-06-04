namespace Rentix.Seguridad.Business.Exceptions;

public class ConflictException : BusinessException
{
    public ConflictException(string message) : base(message)
    {
    }
}
