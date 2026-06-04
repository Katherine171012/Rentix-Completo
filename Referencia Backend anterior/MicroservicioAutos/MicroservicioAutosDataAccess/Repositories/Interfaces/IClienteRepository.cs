using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task<ClienteEntity?> ObtenerPorIdAsync(int idCliente);
        Task<ClienteEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion);

        Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente);
        Task<bool> ExisteCorreoElectronicoCualquierEstadoAsync(string correoElectronico, int? excludeIdCliente);

        Task<ClienteEntity?> ObtenerParaActualizarAsync(int idCliente);
        Task<List<ClienteEntity>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false);
        Task InsertarAsync(ClienteEntity cliente);
        Task EliminarAsync(int idCliente, string? modificadoPorUsuario = null);
        Task<int> GuardarCambiosAsync();
    }
}
