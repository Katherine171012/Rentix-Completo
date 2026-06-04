namespace Rentix.Seguridad.Business.Interfaces;

public interface ITokenService
{
    (string token, DateTime expirationUtc) GenerateToken(int idUsuario, string username, string? correo, IEnumerable<string> roles);
}
