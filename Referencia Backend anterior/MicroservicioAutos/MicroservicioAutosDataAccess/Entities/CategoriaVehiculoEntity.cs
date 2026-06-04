namespace MicroservicioAutosDataAccess.Entities
{
    public class CategoriaVehiculoEntity
    {
        public int IdCategoria { get; set; }

        public Guid CategoriaGuid { get; set; }

        public string NombreCategoria { get; set; } = null!;

        public string? DescripcionCategoria { get; set; }

        public string EstadoCategoria { get; set; } = null!;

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
