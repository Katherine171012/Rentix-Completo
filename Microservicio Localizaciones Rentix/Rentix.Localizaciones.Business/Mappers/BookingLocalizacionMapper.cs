using Rentix.Localizaciones.Business.Common;
using Rentix.Localizaciones.Business.Constants;
using Rentix.Localizaciones.Business.DTOs.Booking.Localizaciones;
using Rentix.Localizaciones.Business.DTOs.Localizacion;

namespace Rentix.Localizaciones.Business.Mappers;

public static class BookingLocalizacionMapper
{
    public static BookingLocalizacionesListDataDto ToListData(
        BusinessPagedResult<LocalizacionResponse> paged,
        int? idCiudad,
        int page,
        int limit)
    {
        var basePath = BookingV2Routes.LocalizacionesBasePath;
        var items = paged.Items.Select(x => ToListItem(x, basePath)).ToList();

        var querySuffix = BuildListQueryString(idCiudad, page, limit);
        var selfHref = $"{basePath}{querySuffix}";

        var totalPages = paged.TotalPages;
        BookingHrefDto? next = null;
        if (page < totalPages && totalPages > 0)
        {
            var nextQuery = BuildListQueryString(idCiudad, page + 1, limit);
            next = new BookingHrefDto { Href = $"{basePath}{nextQuery}" };
        }

        return new BookingLocalizacionesListDataDto
        {
            Localizaciones = items,
            Paginacion = new BookingPaginacionDto
            {
                PaginaActual = paged.PageNumber,
                TotalPaginas = totalPages,
                TotalElementos = paged.TotalRecords,
                ElementosPorPagina = paged.PageSize
            },
            Links = new BookingLocalizacionesCollectionLinksDto
            {
                Self = new BookingHrefDto { Href = selfHref },
                Next = next
            }
        };
    }

    public static BookingLocalizacionListItemDto ToListItem(LocalizacionResponse source, string? basePath = null)
    {
        var pathBase = string.IsNullOrEmpty(basePath) ? BookingV2Routes.LocalizacionesBasePath : basePath;
        return new BookingLocalizacionListItemDto
        {
            IdLocalizacion = source.IdLocalizacion,
            Codigo = source.CodigoLocalizacion,
            Nombre = source.NombreLocalizacion,
            Direccion = source.DireccionLocalizacion,
            Telefono = source.TelefonoContacto,
            Correo = source.CorreoContacto,
            HorarioAtencion = source.HorarioAtencion,
            ZonaHoraria = source.ZonaHoraria,
            Estado = source.EstadoLocalizacion,
            Ciudad = new BookingLocalizacionCiudadDto
            {
                IdCiudad = source.IdCiudad,
                Nombre = source.NombreCiudad ?? string.Empty
            },
            Links = new BookingLocalizacionItemLinksDto
            {
                Self = new BookingHrefDto { Href = $"{pathBase}/{source.IdLocalizacion}" }
            }
        };
    }

    private static string BuildListQueryString(int? idCiudad, int page, int limit)
    {
        var parts = new List<string> { $"page={page}", $"limit={limit}" };
        if (idCiudad.HasValue)
            parts.Insert(0, $"idCiudad={idCiudad.Value}");

        return "?" + string.Join("&", parts);
    }
}
