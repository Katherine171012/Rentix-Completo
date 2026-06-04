using Rentix.Seguridad.DataAccess.Entities;

namespace Rentix.Seguridad.DataAccess.Repositories.Interfaces;

public interface IRolRepository
{
    Task<RolEntity?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default);
    Task<RolEntity?> ObtenerActivoPorNombreNormalizadoAsync(string nombreRol, CancellationToken cancellationToken = default);
    Task<RolEntity?> ObtenerParaActualizarAsync(int idRol, CancellationToken cancellationToken = default);
    Task<List<RolEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(RolEntity rol, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idRol, CancellationToken cancellationToken = default);
}
