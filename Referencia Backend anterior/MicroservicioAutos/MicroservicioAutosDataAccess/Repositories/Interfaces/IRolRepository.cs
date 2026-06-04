using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IRolRepository
    {
        Task<RolEntity?> ObtenerPorIdAsync(int idRol);
        Task<RolEntity?> ObtenerPorNombreAsync(string nombreRol);
        Task<RolEntity?> ObtenerActivoPorNombreNormalizadoAsync(string nombreRol);
        Task<RolEntity?> ObtenerParaActualizarAsync(int idRol);
        Task<List<RolEntity>> ListarAsync();
        Task InsertarAsync(RolEntity rol);
        Task ActualizarAsync(RolEntity rol);
        Task EliminarLogicoAsync(int idRol);
        Task<int> GuardarCambiosAsync();
    }
}
