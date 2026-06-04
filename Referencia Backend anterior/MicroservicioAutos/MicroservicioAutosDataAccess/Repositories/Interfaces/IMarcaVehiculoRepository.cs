using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IMarcaVehiculoRepository
    {
        Task<MarcaVehiculoEntity?> ObtenerPorIdAsync(int idMarca);

        Task<MarcaVehiculoEntity?> ObtenerParaActualizarAsync(int idMarca);

        Task<List<MarcaVehiculoEntity>> ListarAsync(bool soloActivos = false);

        Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca);

        Task<int> ContarVehiculosOperativosPorMarcaAsync(int idMarca);

        Task InsertarAsync(MarcaVehiculoEntity marca);

        Task<int> GuardarCambiosAsync();
    }
}
