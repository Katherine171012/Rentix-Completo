using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Auth;

namespace Rentix.Seguridad.Business.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<DataOperationResult<RegisterUsuarioResponse>> RegisterUsuarioAsync(RegisterUsuarioRequest request, CancellationToken cancellationToken = default);
}
