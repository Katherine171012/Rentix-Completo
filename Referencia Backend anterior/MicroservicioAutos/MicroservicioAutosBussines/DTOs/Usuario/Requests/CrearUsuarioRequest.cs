using System;

namespace MicroservicioAutosBusiness.DTOs.Usuario
{
    public class CrearUsuarioRequest
    {
        public string Username { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Password { get; set; } = null!; // Se mapeará a Hash/Salt en DataManagement
        public string CreadoPorUsuario { get; set; } = null!;
    }
}

