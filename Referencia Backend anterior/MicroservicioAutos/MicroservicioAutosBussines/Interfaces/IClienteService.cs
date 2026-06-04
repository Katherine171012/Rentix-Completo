using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Cliente;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IClienteService
    {
        Task<ClienteResponse> CrearClienteAsync(CrearClienteRequest request, CancellationToken cancellationToken = default);

        Task<ClienteResponse> ActualizarClienteAsync(ActualizarClienteRequest request, CancellationToken cancellationToken = default);

        Task<ClienteResponse?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default);

        Task<ClienteResponse?> ObtenerPorIdentificacionAsync(string identificacion, CancellationToken cancellationToken = default);

        Task<ClienteResponse?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default);

        Task<IEnumerable<ClienteResponse>> ListarClientesAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);

        Task<BusinessPagedResult<ClienteResponse>> BuscarClientesPaginadoAsync(ClienteFiltroRequest filtro, CancellationToken cancellationToken = default);

        Task<OperationResult> InactivarClienteAsync(int idCliente, string usuarioEjecutor, bool forzar = false, CancellationToken cancellationToken = default);
    }
}
