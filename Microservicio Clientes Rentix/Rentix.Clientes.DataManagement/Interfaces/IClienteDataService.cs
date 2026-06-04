using Rentix.Clientes.DataManagement.Common;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.DataManagement.Interfaces;

public interface IClienteDataService
{
    Task<ClienteDataModel?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<ClienteDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);
    Task<ClienteDataModel?> ObtenerPorCorreoNormalizadoAsync(string correo, CancellationToken cancellationToken = default);
    Task<List<ClienteDataModel>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default);
    Task<DataPagedResult<ClienteDataModel>> BuscarPaginadoAsync(ClienteFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<bool> ExisteCorreoCualquierEstadoAsync(string correo, int? excludeIdCliente, CancellationToken cancellationToken = default);
    Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente, CancellationToken cancellationToken = default);
    Task<ClienteDataModel> CrearAsync(ClienteDataModel model, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ClienteDataModel model, CancellationToken cancellationToken = default);
    Task InactivarAsync(int idCliente, string modificadoPorUsuario, CancellationToken cancellationToken = default);
}
