using System;

namespace MicroservicioAutosBusiness.DTOs.Usuario
{
    public class UsuarioFiltroRequest
    {
        public string? Username { get; set; }
        public string? Correo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

