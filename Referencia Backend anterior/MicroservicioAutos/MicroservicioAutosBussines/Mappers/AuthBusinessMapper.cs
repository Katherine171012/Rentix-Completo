using MicroservicioAutosBusiness.DTOs.Auth;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class AuthBusinessMapper
    {
        public static LoginResponse ToResponse(this LoginDataModel model, string token, DateTime expiration)
        {
            return new LoginResponse
            {
                Username = model.Username,
                Correo = string.Empty,
                Activo = model.Activo,
                Token = token,
                ExpirationUtc = expiration
            };
        }
    }
}
