using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Reserva;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<VehiculoDisponibleCommerceItemResponse>> BuscarVehiculosDisponiblesAsync(
            BuscarVehiculosDisponiblesRequest request,
            CancellationToken cancellationToken = default);

        Task<ReservaResponse> CrearReservaAsync(CrearReservaRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> ActualizarReservaAsync(ActualizarReservaRequest request, CancellationToken cancellationToken = default);

        Task<ReservaResponse?> ObtenerPorIdAsync(
            int idReserva,
            string? usuario,
            bool esAdministrador,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<ReservaResponse>> ListarReservasAsync(
            string? usuarioFiltroVendedor,
            bool esAdministrador,
            CancellationToken cancellationToken = default);

        Task<BusinessPagedResult<ReservaResponse>> BuscarReservasAsync(ReservaFiltroRequest filtro, CancellationToken cancellationToken = default);

        Task<ConfirmarReservaOutcome> ConfirmarReservaAsync(
            int idReserva,
            string usuario,
            bool esAdministrador,
            bool esVendedor,
            CancellationToken cancellationToken = default);

        Task<OperationResult> CancelarReservaAsync(
            int idReserva,
            string usuario,
            bool esAdministrador,
            bool esVendedor,
            CancellationToken cancellationToken = default);

        Task<OperationResult> ReprogramarReservaAsync(int idReserva, ReprogramarReservaRequest request, string usuario, CancellationToken cancellationToken = default);

        Task<OperationResult> IniciarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);

        Task<OperationResult> FinalizarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default);
    }
}
