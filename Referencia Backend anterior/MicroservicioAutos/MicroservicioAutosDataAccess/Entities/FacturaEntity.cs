namespace MicroservicioAutosDataAccess.Entities
{
    public class FacturaEntity
    {
        public int IdFactura { get; set; }

        public int FacIdReserva { get; set; }

        public int FacIdCliente { get; set; }

        public string FacNumero { get; set; } = null!;

        public DateTime FacFechaEmisionUtc { get; set; }

        public decimal FacSubtotal { get; set; }

        public decimal FacImpuesto { get; set; }

        public decimal FacTotal { get; set; }

        public string FacEstado { get; set; } = null!;

        public DateTime? FacFechaEliminacionUtc { get; set; }

        public bool FacEsEliminado { get; set; }

        public string? FacCreadoPorUsuario { get; set; }

        public DateTime FacFechaRegistroUtc { get; set; }

        public string? FacModificadoPorUsuario { get; set; }

        public DateTime? FacFechaModificacionUtc { get; set; }

        public string? FacModificadoDesde { get; set; }

        public string? FacAccionUltima { get; set; }

        public byte[]? FacRowVersion { get; set; }

        public Guid FacGuid { get; set; }

        // Navegación
        public ReservaEntity Reserva { get; set; } = null!;

        public ClienteEntity Cliente { get; set; } = null!;
    }
}
