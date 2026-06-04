using Rentix.Clientes.DataAccess.Entities;

namespace Rentix.Clientes.DataAccess.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<ClienteEntity?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<ClienteEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);
    Task<ClienteEntity?> ObtenerPorCorreoNormalizadoAsync(string correo, CancellationToken cancellationToken = default);
    Task<ClienteEntity?> ObtenerParaActualizarAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<List<ClienteEntity>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<ClienteEntity> Items, long Total)> BuscarPaginadoAsync(ClienteListFilter filtro, CancellationToken cancellationToken = default);
    Task<bool> ExisteCorreoCualquierEstadoAsync(string correo, int? excludeIdCliente, CancellationToken cancellationToken = default);
    Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente, CancellationToken cancellationToken = default);
    Task InsertarAsync(ClienteEntity entity, CancellationToken cancellationToken = default);
}
