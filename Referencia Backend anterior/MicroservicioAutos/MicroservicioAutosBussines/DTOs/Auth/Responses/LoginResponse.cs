using System;
using System.Collections.Generic;

namespace MicroservicioAutosBusiness.DTOs.Auth
{
    public class LoginResponse
    {
        public int IdUsuario { get; set; }
        public string Username { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public bool Activo { get; set; }
        public IReadOnlyCollection<string> Roles { get; set; } = new List<string>().AsReadOnly();
        public string? Token { get; set; }
        public DateTime? ExpirationUtc { get; set; }
    }
}

