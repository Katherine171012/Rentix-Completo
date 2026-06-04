using System;

namespace MicroservicioAutosBusiness.DTOs.Cliente
{
    public class CrearClienteRequest
    {
        public string CliNombres { get; set; } = null!;
        public string CliApellidos { get; set; } = null!;
        public string? CliRazonSocial { get; set; }
        public string CliTipoIdentificacion { get; set; } = null!;
        public string CliNumeroIdentificacion { get; set; } = null!;
        public string CliCorreoElectronico { get; set; } = null!;
        public string CliTelefono { get; set; } = null!;
        public string? CliDireccion { get; set; }
        public bool CliEsPersonaJuridica { get; set; }
        public string? CliCreadoPorUsuario { get; set; }
    }
}

