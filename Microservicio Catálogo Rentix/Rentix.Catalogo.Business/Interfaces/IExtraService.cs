using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.Extra;

namespace Rentix.Catalogo.Business.Interfaces;

public interface IExtraService
{
    Task<ExtraResponse> CrearExtraAsync(CrearExtraRequest request, CancellationToken cancellationToken = default);
    Task<ExtraResponse?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default);
    Task<IEnumerable<ExtraResponse>> ListarExtrasAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarExtraAsync(ActualizarExtraRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarExtraAsync(int idExtra, CancellationToken cancellationToken = default);
}
