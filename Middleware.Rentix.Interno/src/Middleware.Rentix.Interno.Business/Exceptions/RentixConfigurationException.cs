namespace Middleware.Rentix.Interno.Business.Exceptions;

public sealed class RentixConfigurationException : Exception
{
    public RentixConfigurationException(string message) : base(message) { }
    public int StatusCode => 503;
}
