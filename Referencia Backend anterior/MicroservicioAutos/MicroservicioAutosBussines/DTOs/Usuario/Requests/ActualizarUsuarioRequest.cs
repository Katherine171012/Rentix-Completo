using System;

namespace MicroservicioAutosBusiness.DTOs.Usuario
{
    public class ActualizarUsuarioRequest
    {
        public int IdUsuario { get; set; }
        public string Correo { get; set; } = null!;
        public string EstadoUsuario { get; set; } = null!;
        public bool Activo { get; set; }
        public string? ModificadoPorUsuario { get; set; }
    }
}

