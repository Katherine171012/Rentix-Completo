namespace MicroservicioAutosBusiness.DTOs.Localizacion
{
    public class CrearLocalizacionRequest
    {
        public string NombreLocalizacion { get; set; } = null!;
        public int IdCiudad { get; set; }
        public string DireccionLocalizacion { get; set; } = null!;
        public string TelefonoContacto { get; set; } = null!;
        public string CorreoContacto { get; set; } = null!;
        public string HorarioAtencion { get; set; } = null!;
        public string ZonaHoraria { get; set; } = null!;
        public string CreadoPorUsuario { get; set; } = null!;
        public string OrigenRegistro { get; set; } = null!;
    }
}

