using System;

namespace MicroservicioAutosBusiness.DTOs.Usuario
{
    public class UsuarioResponse
    {
        public int IdUsuario { get; set; }
        public Guid UsuarioGuid { get; set; }
        public string Username { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string EstadoUsuario { get; set; } = null!;
        public bool Activo { get; set; }
        public DateTime FechaRegistroUtc { get; set; }
    }
}

