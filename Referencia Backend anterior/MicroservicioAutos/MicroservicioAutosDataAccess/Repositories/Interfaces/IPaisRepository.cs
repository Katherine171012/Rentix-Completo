using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IPaisRepository
    {
        Task<PaisEntity?> ObtenerPorIdAsync(int idPais);

        Task<PaisEntity?> ObtenerParaActualizarAsync(int idPais);

        Task<List<PaisEntity>> ListarAsync(bool soloActivos = false);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdPais);

        Task<int> ContarCiudadesCatalogoActivasPorPaisAsync(int idPais);

        Task InsertarAsync(PaisEntity pais);

        Task<int> GuardarCambiosAsync();
    }
}
