namespace MicroservicioAutosDataManagement.Models
{
    public class LocalizacionFiltroDataModel
    {
        /// <summary>Búsqueda amplia: nombre, código o dirección (contiene, sin distinguir mayúsculas).</summary>
        public string? Parametro { get; set; }

        public string? NombreLocalizacion { get; set; }
        public string? CodigoLocalizacion { get; set; }
        public int? IdCiudad { get; set; }
        public string? EstadoLocalizacion { get; set; }

        /// <summary>Solo ACT (p. ej. selectores commerce / reservas).</summary>
        public bool SoloActivos { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
