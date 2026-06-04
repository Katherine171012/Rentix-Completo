using System;

namespace MicroservicioAutosBusiness.DTOs.Cliente
{
    public class ActualizarClienteRequest
    {
        public int IdCliente { get; set; }
        public string CliNombres { get; set; } = null!;
        public string CliApellidos { get; set; } = null!;
        public string? CliRazonSocial { get; set; }
        public string CliCorreoElectronico { get; set; } = null!;
        public string CliTelefono { get; set; } = null!;
        public string? CliDireccion { get; set; }
        public string CliEstado { get; set; } = null!;
        public string? CliModificadoPorUsuario { get; set; }
        public string? CliModificadoDesde { get; set; }
    }
}

