namespace MicroservicioAutosDataManagement.Models
{
    public class ReservaDataModel
    {
        public int IdReserva { get; set; }
        public Guid ResGuid { get; set; }
        public int ResIdCliente { get; set; }
        public int ResIdVehiculo { get; set; }
        public DateTime ResFechaInicio { get; set; }
        public DateTime ResFechaFin { get; set; }
        public decimal ResPrecioPorDia { get; set; }
        public decimal ResSubtotal { get; set; }
        public decimal ResTotalExtra { get; set; }
        public decimal ResTotal { get; set; }
        public string ResEstado { get; set; } = null!;
        public string? ResObservacion { get; set; }
        public bool ResEsEliminado { get; set; }
        public DateTime ResFechaRegistroUtc { get; set; }
        public string? ResCreadoPorUsuario { get; set; }
        public string? ResModificadoPorUsuario { get; set; }
        public DateTime? ResFechaModificacionUtc { get; set; }
        public string? ResModificadoDesde { get; set; }
        public string? ResAccionUltima { get; set; }
    }
}
