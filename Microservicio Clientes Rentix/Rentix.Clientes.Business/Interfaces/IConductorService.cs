using Rentix.Clientes.Business.Common;
using Rentix.Clientes.Business.DTOs.Booking;
using Rentix.Clientes.Business.DTOs.Conductor;

namespace Rentix.Clientes.Business.Interfaces;

public interface IConductorService
{
    Task<ConductorResponse> CrearConductorAsync(CrearConductorRequest request, CancellationToken cancellationToken = default);
    Task<BookingConductorIdResponse> ObtenerOCrearConductorBookingAsync(BookingObtenerOCrearConductorRequest request, CancellationToken cancellationToken = default);
    Task<ConductorResponse?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default);
    Task<IEnumerable<ConductorResponse>> ListarConductoresAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<ConductorResponse>> BuscarConductoresAsync(ConductorFiltroRequest filtro, CancellationToken cancellationToken = default);
    Task<ConductorResponse> ActualizarConductorAsync(ActualizarConductorRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarConductorAsync(int idConductor, string? usuarioEjecutor = null, CancellationToken cancellationToken = default);
}
