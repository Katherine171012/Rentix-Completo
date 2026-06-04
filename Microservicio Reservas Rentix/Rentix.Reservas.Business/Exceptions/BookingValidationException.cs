namespace Rentix.Reservas.Business.Exceptions;

/// <summary>
/// Validación Booking V2 con código HTTP según contrato (400 vs 422).
/// </summary>
public sealed class BookingValidationException : Exception
{
    public BookingValidationException(string message, bool esFechasInvalidas)
        : base(message)
    {
        EsFechasInvalidas = esFechasInvalidas;
    }

    public bool EsFechasInvalidas { get; }
}
