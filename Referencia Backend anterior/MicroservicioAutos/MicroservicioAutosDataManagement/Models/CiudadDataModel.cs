namespace MicroservicioAutosDataManagement.Models
{
    public class CiudadDataModel
    {
        public int IdCiudad { get; set; }

        public Guid CiudadGuid { get; set; }

        public string NombreCiudad { get; set; } = null!;

        public int IdPais { get; set; }

        public string? NombrePais { get; set; }

        public string EstadoCiudad { get; set; } = null!;

        public bool EsEliminado { get; set; }

        public DateTime FechaRegistroUtc { get; set; }

        public string CreadoPorUsuario { get; set; } = null!;

        public DateTime? FechaModificacionUtc { get; set; }

        public string? ModificadoPorUsuario { get; set; }

        public byte[] RowVersion { get; set; } = null!;
    }
}
