using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IFacturaRepository
    {
        Task<FacturaEntity?> ObtenerPorIdAsync(int idFactura);
        Task<FacturaEntity?> ObtenerPorNumeroAsync(string numero);
        Task<bool> ExisteNumeroFacturaAsync(string numero);
        Task<FacturaEntity?> ObtenerParaActualizarAsync(int idFactura);
        Task<List<FacturaEntity>> ListarAsync();
        Task<List<FacturaEntity>> ListarPorClienteAsync(int idCliente);
        Task<List<FacturaEntity>> ListarPorReservaAsync(int idReserva);
        Task InsertarAsync(FacturaEntity factura);
        Task EliminarAsync(int idFactura);
        Task<int> GuardarCambiosAsync();
    }
}
