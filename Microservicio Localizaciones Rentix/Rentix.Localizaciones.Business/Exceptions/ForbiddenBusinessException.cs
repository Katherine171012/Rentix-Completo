namespace Rentix.Localizaciones.Business.Exceptions;

public class ForbiddenBusinessException : Exception
{
    public ForbiddenBusinessException(string message) : base(message)
    {
    }
}
