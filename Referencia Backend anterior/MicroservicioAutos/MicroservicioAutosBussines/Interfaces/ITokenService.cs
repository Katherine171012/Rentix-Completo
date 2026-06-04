using System;
using System.Collections.Generic;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface ITokenService
    {
        (string token, DateTime expirationUtc) GenerateToken(int idUsuario, string username, string? correo, IEnumerable<string> roles);
    }
}

