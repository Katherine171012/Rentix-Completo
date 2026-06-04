using Rentix.Clientes.Business.Common;
using Rentix.Clientes.Business.DTOs.Booking;
using Rentix.Clientes.Business.DTOs.Cliente;

namespace Rentix.Clientes.Business.Interfaces;

public interface IClienteService
{
    Task<ClienteResponse> CrearClienteAsync(CrearClienteRequest request, string? creadoPorUsuario = null, CancellationToken cancellationToken = default);
    Task<BookingClienteIdResponse> ObtenerOCrearClienteBookingAsync(BookingObtenerOCrearClienteRequest request, CancellationToken cancellationToken = default);
    Task<ClienteResponse?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<ClienteResponse?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);
    /// <summary>En este microservicio se interpreta como correo electrónico normalizado (claim típico del token).</summary>
    Task<ClienteResponse?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<IEnumerable<ClienteResponse>> ListarClientesAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default);
    Task<BusinessPagedResult<ClienteResponse>> BuscarClientesPaginadoAsync(ClienteFiltroRequest filtro, CancellationToken cancellationToken = default);
    Task<ClienteResponse> ActualizarClienteAsync(ActualizarClienteRequest request, string? modificadoPorUsuario = null, CancellationToken cancellationToken = default);
    /// <param name="forzar">Reservado por compatibilidad con el monolito; en este micro no aplica validación de reservas.</param>
    Task<OperationResult> InactivarClienteAsync(int idCliente, string usuarioEjecutor, bool forzar = false, CancellationToken cancellationToken = default);
}
