using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IClienteDataService
    {
        Task<ClienteDataModel?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default);
        Task<ClienteDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);

        Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente, CancellationToken cancellationToken = default);
        Task<bool> ExisteCorreoElectronicoCualquierEstadoAsync(string correoElectronico, int? excludeIdCliente, CancellationToken cancellationToken = default);

        Task<List<ClienteDataModel>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);
        Task<DataPagedResult<ClienteDataModel>> BuscarPaginadoAsync(ClienteFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task<ClienteDataModel> CrearAsync(ClienteDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(ClienteDataModel model, CancellationToken cancellationToken = default);
        Task InactivarAsync(int idCliente, string usuarioEjecutor, CancellationToken cancellationToken = default);
    }
}
