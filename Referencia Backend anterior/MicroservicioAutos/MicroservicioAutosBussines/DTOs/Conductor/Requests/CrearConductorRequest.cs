using System;

namespace MicroservicioAutosBusiness.DTOs.Conductor
{
    public class CrearConductorRequest
    {
        public string TipoIdentificacion { get; set; } = null!;
        public string NumeroIdentificacion { get; set; } = null!;
        public string ConNombre1 { get; set; } = null!;
        public string? ConNombre2 { get; set; }
        public string ConApellido1 { get; set; } = null!;
        public string? ConApellido2 { get; set; }
        public string NumeroLicencia { get; set; } = null!;
        public DateOnly FechaVencimientoLicencia { get; set; }
        public byte EdadConductor { get; set; }
        public string ConTelefono { get; set; } = null!;
        public string ConCorreo { get; set; } = null!;
        public string CreadoPorUsuario { get; set; } = null!;
        public string OrigenRegistro { get; set; } = null!;
    }
}

