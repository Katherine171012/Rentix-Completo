using System;
using System.Collections.Generic;

namespace MicroservicioAutosBusiness.DTOs.Cliente
{
    public class ClienteResponse
    {
        public int IdCliente { get; set; }
        public Guid CliGuid { get; set; }
        public string CliNombres { get; set; } = null!;
        public string CliApellidos { get; set; } = null!;
        public string? CliRazonSocial { get; set; }
        public string CliTipoIdentificacion { get; set; } = null!;
        public string CliNumeroIdentificacion { get; set; } = null!;
        public string CliCorreoElectronico { get; set; } = null!;
        public string CliTelefono { get; set; } = null!;
        public string? CliDireccion { get; set; }
        public bool CliEsPersonaJuridica { get; set; }
        public string CliEstado { get; set; } = null!;

        public bool CliEsEliminado { get; set; }

        public IReadOnlyList<string> Advertencias { get; set; } = Array.Empty<string>();

        public DateTime CliFechaRegistroUtc { get; set; }
    }
}

