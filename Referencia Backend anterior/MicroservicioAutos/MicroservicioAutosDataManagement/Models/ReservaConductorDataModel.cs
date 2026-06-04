namespace MicroservicioAutosDataManagement.Models
{
    public class ReservaConductorDataModel
    {
        public int IdReservaXConductor { get; set; }
        public int RxcIdReserva { get; set; }
        public int RxcIdConductor { get; set; }
        public string? CodigoConductor { get; set; }
        public string? NombreConductor { get; set; }
        public string? NumeroLicencia { get; set; }
        public DateOnly? FechaVencimientoLicencia { get; set; }
        public string? EstadoConductor { get; set; }
        public bool ConductorEsEliminado { get; set; }
        public bool RxcEsPrincipal { get; set; }
        public string RxcEstado { get; set; } = null!;
        public DateTime RxcFechaRegistroUtc { get; set; }
    }
}
