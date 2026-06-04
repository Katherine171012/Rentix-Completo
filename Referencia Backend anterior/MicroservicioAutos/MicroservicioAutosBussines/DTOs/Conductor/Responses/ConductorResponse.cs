using System;
using System.Collections.Generic;

namespace MicroservicioAutosBusiness.DTOs.Conductor
{
    public class ConductorResponse
    {
        public int IdConductor { get; set; }
        public Guid ConductorGuid { get; set; }
        public string CodigoConductor { get; set; } = null!;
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
        public string EstadoConductor { get; set; } = null!;

        public bool EsEliminado { get; set; }

        /// <summary>Advertencias de negocio (p. ej. licencia vencida) sin impedir la operación.</summary>
        public IReadOnlyList<string> Advertencias { get; set; } = Array.Empty<string>();

        public DateTime FechaRegistroUtc { get; set; }
    }
}

