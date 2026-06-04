namespace Rentix.Catalogo.Business.Constants;

/// <summary>
/// Semántica de disponibilidad en Booking V2 (contrato RedCar).
/// </summary>
public static class BookingContratoNotas
{
    /// <summary>
    /// E1 GET /api/v2/booking/vehiculos devuelve candidatos de catálogo (vehículo activo, en sede, filtros aplicados).
    /// El campo <c>disponibilidad.disponible</c> en la respuesta de E1 indica solo elegibilidad de catálogo,
    /// no comprueba solapes con reservas existentes (dominio MS.Reservas).
    /// </summary>
    public const string E1DisponibleSoloCatalogo =
        "E1: disponible refleja elegibilidad en catálogo. La disponibilidad real en fechas debe confirmarse con E3 GET /api/v2/booking/reservas/{idVehiculo}/disponibilidad (MS.Reservas o Bus) antes de crear la reserva.";

    /// <summary>
    /// E3 es obligatorio antes de confirmar (POST E8), según flujo Booking documentado en Contrato_API_Vehiculos_Rentix_V2.md.
    /// </summary>
    public const string E3ObligatorioAntesDeConfirmar =
        "Invocar E3 inmediatamente antes de POST /api/v2/booking/reservas para validar solape de reservas en las fechas indicadas.";
}
