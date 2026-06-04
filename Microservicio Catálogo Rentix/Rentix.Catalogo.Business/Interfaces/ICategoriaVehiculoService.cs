using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.CategoriaVehiculo;

namespace Rentix.Catalogo.Business.Interfaces;

public interface ICategoriaVehiculoService
{
    Task<CategoriaVehiculoResponse> CrearCategoriaAsync(CrearCategoriaVehiculoRequest request, CancellationToken cancellationToken = default);
    Task<CategoriaVehiculoResponse?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default);
    Task<IEnumerable<CategoriaVehiculoResponse>> ListarCategoriasAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarCategoriaAsync(ActualizarCategoriaVehiculoRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarCategoriaAsync(int idCategoria, bool forzar, CancellationToken cancellationToken = default);
}
