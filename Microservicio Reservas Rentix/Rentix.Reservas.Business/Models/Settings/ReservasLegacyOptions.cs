namespace Rentix.Reservas.Business.Models.Settings;

/// <summary>
/// Valores por defecto para compatibilidad con el contrato CrearReserva del monolito (sin localizaciones en el body).
/// </summary>
public class ReservasLegacyOptions
{
    public const string SectionName = "ReservasLegacy";

    public int IdLocalizacionRecogidaPorDefecto { get; set; } = 1;
    public int IdLocalizacionDevolucionPorDefecto { get; set; } = 1;
    public string OrigenCanalReservaDefault { get; set; } = "MS_AUTOS_LEGACY";
    public string ServicioOrigenDefault { get; set; } = "MicroservicioAutos";
    public decimal ImpuestoPorcentajeConfirmar { get; set; } = 15;
    public short EdadConductorPorDefecto { get; set; } = 25;
}
