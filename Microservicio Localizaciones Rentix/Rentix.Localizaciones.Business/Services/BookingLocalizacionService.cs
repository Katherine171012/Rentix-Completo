using Microsoft.Extensions.Logging;
using Rentix.Localizaciones.Business.DTOs.Booking.Localizaciones;
using Rentix.Localizaciones.Business.DTOs.Localizacion;
using Rentix.Localizaciones.Business.Helpers;
using Rentix.Localizaciones.Business.Interfaces;
using Rentix.Localizaciones.Business.Mappers;
using Rentix.Localizaciones.DataAccess.Constants;

namespace Rentix.Localizaciones.Business.Services;

public class BookingLocalizacionService : IBookingLocalizacionService
{
    private readonly ILocalizacionService _localizacionService;
    private readonly ILogger<BookingLocalizacionService> _logger;

    public BookingLocalizacionService(
        ILocalizacionService localizacionService,
        ILogger<BookingLocalizacionService> logger)
    {
        _localizacionService = localizacionService;
        _logger = logger;
    }

    public async Task<BookingLocalizacionesListDataDto> ListarParaBookingAsync(
        int? idCiudad,
        int page,
        int limit,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Booking listar localizaciones: idCiudad={IdCiudad} page={Page} limit={Limit}", idCiudad, page, limit);

        var filtro = new LocalizacionFiltroRequest
        {
            IdCiudad = idCiudad,
            SoloActivos = true,
            PageNumber = page,
            PageSize = limit
        };

        var paged = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "listar localizaciones booking",
            ct => _localizacionService.BuscarLocalizacionesAsync(filtro, ct),
            cancellationToken);

        return BookingLocalizacionMapper.ToListData(paged, idCiudad, page, limit);
    }

    public async Task<BookingLocalizacionDetailDataDto?> ObtenerDetalleParaBookingAsync(
        int idLocalizacion,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Booking obtener localización: id={IdLocalizacion}", idLocalizacion);

        var loc = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "obtener localización booking",
            ct => _localizacionService.ObtenerPorIdAsync(idLocalizacion, ct),
            cancellationToken);

        if (loc is null || !CatalogoEstados.EsActivo(loc.EstadoLocalizacion))
            return null;

        return new BookingLocalizacionDetailDataDto
        {
            Localizacion = BookingLocalizacionMapper.ToListItem(loc)
        };
    }
}
