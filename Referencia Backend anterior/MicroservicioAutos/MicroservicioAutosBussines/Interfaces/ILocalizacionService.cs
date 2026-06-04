using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Localizacion;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface ILocalizacionService
    {
        Task<LocalizacionResponse> CrearLocalizacionAsync(CrearLocalizacionRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> ActualizarLocalizacionAsync(ActualizarLocalizacionRequest request, CancellationToken cancellationToken = default);
        Task<LocalizacionResponse?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default);
        Task<IEnumerable<LocalizacionResponse>> ListarLocalizacionesAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
        Task<BusinessPagedResult<LocalizacionResponse>> BuscarLocalizacionesAsync(LocalizacionFiltroRequest filtro, CancellationToken cancellationToken = default);
        Task<OperationResult> InactivarLocalizacionAsync(int idLocalizacion, bool forzar, CancellationToken cancellationToken = default);
    }
}
