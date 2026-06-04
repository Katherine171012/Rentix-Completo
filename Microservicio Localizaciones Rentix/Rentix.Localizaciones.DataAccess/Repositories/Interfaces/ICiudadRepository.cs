using Rentix.Localizaciones.DataAccess.Entities;

namespace Rentix.Localizaciones.DataAccess.Repositories.Interfaces;

public interface ICiudadRepository
{
    Task<CiudadEntity?> ObtenerPorIdAsync(int idCiudad);
    Task<CiudadEntity?> ObtenerParaActualizarAsync(int idCiudad);
    Task<List<CiudadEntity>> ListarAsync(bool soloActivos = false);
    Task<List<CiudadEntity>> ListarPorPaisAsync(int idPais, bool soloActivos = false);
    Task<bool> ExisteNombreEnPaisNormalizadoAsync(int idPais, string nombreCiudad, int? excludeIdCiudad);
    Task<int> ContarLocalizacionesCatalogoActivasPorCiudadAsync(int idCiudad);
    Task InsertarAsync(CiudadEntity ciudad);
}
