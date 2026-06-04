using System;

namespace MicroservicioAutosBusiness.DTOs.UsuarioRol
{
    public class UsuarioRolResponse
    {
        public int IdUsuarioRol { get; set; }
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string? NombreRol { get; set; }
        public string EstadoUsuarioRol { get; set; } = null!;
        public bool Activo { get; set; }
        public DateTime FechaRegistroUtc { get; set; }
    }
}

