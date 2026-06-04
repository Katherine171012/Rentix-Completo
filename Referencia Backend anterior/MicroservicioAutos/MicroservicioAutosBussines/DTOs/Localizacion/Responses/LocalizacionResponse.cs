using System;

namespace MicroservicioAutosBusiness.DTOs.Localizacion
{
    public class LocalizacionResponse
    {
        public int IdLocalizacion { get; set; }
        public Guid LocalizacionGuid { get; set; }
        public string CodigoLocalizacion { get; set; } = null!;
        public string NombreLocalizacion { get; set; } = null!;
        public int IdCiudad { get; set; }
        public string? NombreCiudad { get; set; }
        public string DireccionLocalizacion { get; set; } = null!;
        public string TelefonoContacto { get; set; } = null!;
        public string CorreoContacto { get; set; } = null!;
        public string HorarioAtencion { get; set; } = null!;
        public string ZonaHoraria { get; set; } = null!;
        public string EstadoLocalizacion { get; set; } = null!;

        public bool EsEliminado { get; set; }

        public DateTime FechaRegistroUtc { get; set; }
    }
}

