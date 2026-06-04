namespace MicroservicioAutosDataAccess.Entities
{
    public class MarcaVehiculoEntity
    {
        public int IdMarca { get; set; }

        public Guid MarcaGuid { get; set; }

        public string NombreMarca { get; set; } = null!;

        public string EstadoMarca { get; set; } = null!;

        public bool EsEliminado { get; set; }

        public DateTime FechaRegistroUtc { get; set; }

        public string CreadoPorUsuario { get; set; } = null!;

        public DateTime? FechaModificacionUtc { get; set; }

        public string? ModificadoPorUsuario { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        // Navegación
        public ICollection<VehiculoEntity> Vehiculos { get; set; } = new List<VehiculoEntity>();
    }
}
