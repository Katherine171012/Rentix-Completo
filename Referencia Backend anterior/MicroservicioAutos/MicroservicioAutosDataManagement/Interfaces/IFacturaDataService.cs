using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IFacturaDataService
    {
        Task<FacturaDataModel?> ObtenerPorIdAsync(int idFactura, CancellationToken cancellationToken = default);
        Task<FacturaDataModel?> ObtenerPorNumeroAsync(string numero, CancellationToken cancellationToken = default);
        Task<List<FacturaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
        Task<List<FacturaDataModel>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default);
        Task<List<FacturaDataModel>> ListarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default);
        Task<DataPagedResult<FacturaDataModel>> BuscarPaginadoAsync(FacturaFiltroDataModel filtro, CancellationToken cancellationToken = default);
        Task<FacturaDataModel> CrearAsync(FacturaDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(FacturaDataModel model, CancellationToken cancellationToken = default);
        Task CambiarEstadoAsync(int idFactura, string estado, string? modificadoPorUsuario, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idFactura, CancellationToken cancellationToken = default);
    }
}
