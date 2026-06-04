using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface ICategoriaVehiculoRepository
    {
        Task<CategoriaVehiculoEntity?> ObtenerPorIdAsync(int idCategoria);

        Task<CategoriaVehiculoEntity?> ObtenerParaActualizarAsync(int idCategoria);

        Task<List<CategoriaVehiculoEntity>> ListarAsync(bool soloActivos = false);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria);

        Task<int> ContarVehiculosOperativosPorCategoriaAsync(int idCategoria);

        Task InsertarAsync(CategoriaVehiculoEntity categoria);

        Task<int> GuardarCambiosAsync();
    }
}
