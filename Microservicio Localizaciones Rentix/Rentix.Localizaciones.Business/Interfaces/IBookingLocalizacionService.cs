using Rentix.Localizaciones.Business.DTOs.Booking.Common;
using Rentix.Localizaciones.Business.DTOs.Booking.Localizaciones;

namespace Rentix.Localizaciones.Business.Interfaces;

public interface IBookingLocalizacionService
{
    Task<BookingLocalizacionesListDataDto> ListarParaBookingAsync(int? idCiudad, int page, int limit, CancellationToken cancellationToken = default);

    Task<BookingLocalizacionDetailDataDto?> ObtenerDetalleParaBookingAsync(int idLocalizacion, CancellationToken cancellationToken = default);
}
