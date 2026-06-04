using Rentix.Catalogo.DataAccess.Entities;

namespace Rentix.Catalogo.DataAccess.Repositories.Interfaces;

public interface IExtraRepository
{
    Task<ExtraEntity?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default);
    Task<ExtraEntity?> ObtenerParaActualizarAsync(int idExtra, CancellationToken cancellationToken = default);
    Task<List<ExtraEntity>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default);
    Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra, CancellationToken cancellationToken = default);
    Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra, CancellationToken cancellationToken = default);
    Task InsertarAsync(ExtraEntity entity, CancellationToken cancellationToken = default);
}
