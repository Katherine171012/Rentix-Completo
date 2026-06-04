using Rentix.Localizaciones.Business.Common;
using Rentix.Localizaciones.Business.DTOs.Localizacion;

namespace Rentix.Localizaciones.Business.Interfaces;

public interface ILocalizacionService
{
    Task<LocalizacionResponse> CrearLocalizacionAsync(CrearLocalizacionRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarLocalizacionAsync(ActualizarLocalizacionRequest request, CancellationToken cancellationToken = default);
    Task<LocalizacionResponse?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocalizacionResponse>> ListarLocalizacionesAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<LocalizacionResponse>> BuscarLocalizacionesAsync(LocalizacionFiltroRequest filtro, CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarLocalizacionAsync(int idLocalizacion, bool forzar, CancellationToken cancellationToken = default);
}
