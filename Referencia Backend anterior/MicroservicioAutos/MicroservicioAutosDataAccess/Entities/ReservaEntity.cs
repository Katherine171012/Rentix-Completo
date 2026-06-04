namespace MicroservicioAutosDataAccess.Entities
{
    public class ReservaEntity
    {
        public int IdReserva { get; set; }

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

        public DateTime? ResFechaConfirmacionUtc { get; set; }

        public DateTime? ResFechaCancelacionUtc { get; set; }

        public DateTime? ResFechaEliminacionUtc { get; set; }

        public bool ResEsEliminado { get; set; }

        public string? ResCreadoPorUsuario { get; set; }

        public DateTime ResFechaRegistroUtc { get; set; }

        public string? ResModificadoPorUsuario { get; set; }

        public DateTime? ResFechaModificacionUtc { get; set; }

        public string? ResModificadoDesde { get; set; }

        public string? ResAccionUltima { get; set; }

        public byte[]? ResRowVersion { get; set; }

        public Guid ResGuid { get; set; }

        // Navegación
        public ClienteEntity Cliente { get; set; } = null!;

        public VehiculoEntity Vehiculo { get; set; } = null!;

        public ICollection<FacturaEntity> Facturas { get; set; } = new List<FacturaEntity>();

        public ICollection<ReservaExtraEntity> ReservaExtras { get; set; } = new List<ReservaExtraEntity>();

        public ICollection<ReservaConductorEntity> ReservaConductores { get; set; } = new List<ReservaConductorEntity>();
    }
}
