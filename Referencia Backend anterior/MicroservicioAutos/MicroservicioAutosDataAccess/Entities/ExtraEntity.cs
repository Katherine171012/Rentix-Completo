namespace MicroservicioAutosDataAccess.Entities
{
    public class ExtraEntity
    {
        public int IdExtra { get; set; }

        public Guid ExtraGuid { get; set; }

        public string CodigoExtra { get; set; } = null!;

        public string NombreExtra { get; set; } = null!;

        public string DescripcionExtra { get; set; } = null!;

        public decimal ValorFijo { get; set; }

        public string EstadoExtra { get; set; } = null!;

        public bool EsEliminado { get; set; }

        public DateTime FechaRegistroUtc { get; set; }

        public string CreadoPorUsuario { get; set; } = null!;

        public byte[] RowVersion { get; set; } = null!;

        public string OrigenRegistro { get; set; } = null!;

        // Navegación
        public ICollection<ReservaExtraEntity> ReservaExtras { get; set; } = new List<ReservaExtraEntity>();
    }
}
