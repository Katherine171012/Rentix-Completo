namespace MicroservicioAutosBusiness.DTOs.Localizacion
{
    public class LocalizacionFiltroRequest
    {
        /// <summary>Búsqueda por texto en nombre, código o dirección.</summary>
        public string? Parametro { get; set; }

        public string? CodigoLocalizacion { get; set; }
        public string? NombreLocalizacion { get; set; }
        public int? IdCiudad { get; set; }
        public string? EstadoLocalizacion { get; set; }

        /// <summary>Solo localizaciones ACT.</summary>
        public bool SoloActivos { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

