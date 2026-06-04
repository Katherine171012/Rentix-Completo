using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Auth;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

        Task<DataOperationResult<RegisterClienteResponse>> RegisterClienteAsync(
            RegisterClienteRequest request,
            CancellationToken cancellationToken = default);
    }
}
