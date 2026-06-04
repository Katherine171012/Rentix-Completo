namespace MicroservicioAutosDataAccess.Entities
{
    public class PaisEntity
    {
        public int IdPais { get; set; }

        public Guid PaisGuid { get; set; }

        public string NombrePais { get; set; } = null!;

        public string EstadoPais { get; set; } = null!;

        public bool EsEliminado { get; set; }

        public DateTime FechaRegistroUtc { get; set; }

        public string CreadoPorUsuario { get; set; } = null!;

        public DateTime? FechaModificacionUtc { get; set; }

        public string? ModificadoPorUsuario { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        // Navegación
        public ICollection<CiudadEntity> Ciudades { get; set; } = new List<CiudadEntity>();
    }
}
