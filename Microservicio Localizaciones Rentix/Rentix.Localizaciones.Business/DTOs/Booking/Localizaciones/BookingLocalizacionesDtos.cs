using System.Text.Json.Serialization;

namespace Rentix.Localizaciones.Business.DTOs.Booking.Localizaciones;

public class BookingHrefDto
{
    [JsonPropertyName("href")]
    public string Href { get; set; } = string.Empty;
}

public class BookingLocalizacionItemLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = null!;
}

public class BookingLocalizacionesCollectionLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = null!;

    [JsonPropertyName("next")]
    public BookingHrefDto? Next { get; set; }
}

public class BookingLocalizacionCiudadDto
{
    [JsonPropertyName("idCiudad")]
    public int IdCiudad { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}

public class BookingLocalizacionListItemDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; set; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("direccion")]
    public string Direccion { get; set; } = string.Empty;

    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [JsonPropertyName("correo")]
    public string Correo { get; set; } = string.Empty;

    [JsonPropertyName("horarioAtencion")]
    public string HorarioAtencion { get; set; } = string.Empty;

    [JsonPropertyName("zonaHoraria")]
    public string ZonaHoraria { get; set; } = string.Empty;

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("ciudad")]
    public BookingLocalizacionCiudadDto Ciudad { get; set; } = null!;

    [JsonPropertyName("_links")]
    public BookingLocalizacionItemLinksDto Links { get; set; } = null!;
}

public class BookingPaginacionDto
{
    [JsonPropertyName("paginaActual")]
    public int PaginaActual { get; set; }

    [JsonPropertyName("totalPaginas")]
    public int TotalPaginas { get; set; }

    [JsonPropertyName("totalElementos")]
    public long TotalElementos { get; set; }

    [JsonPropertyName("elementosPorPagina")]
    public int ElementosPorPagina { get; set; }
}

public class BookingLocalizacionesListDataDto
{
    [JsonPropertyName("localizaciones")]
    public IReadOnlyList<BookingLocalizacionListItemDto> Localizaciones { get; set; } = Array.Empty<BookingLocalizacionListItemDto>();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; set; } = null!;

    [JsonPropertyName("_links")]
    public BookingLocalizacionesCollectionLinksDto Links { get; set; } = null!;
}

public class BookingLocalizacionDetailDataDto
{
    [JsonPropertyName("localizacion")]
    public BookingLocalizacionListItemDto Localizacion { get; set; } = null!;
}
