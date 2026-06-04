using System.Text.Json.Serialization;

namespace Middleware.Rentix.Business.Booking.Dtos;

public static class BookingContractPaths
{
    public const string Base = "/api/v2/booking";
}

public sealed class BookingPaginacionDto
{
    [JsonPropertyName("paginaActual")]
    public int PaginaActual { get; set; }

    [JsonPropertyName("totalPaginas")]
    public int TotalPaginas { get; set; }

    [JsonPropertyName("totalElementos")]
    public int TotalElementos { get; set; }

    [JsonPropertyName("elementosPorPagina")]
    public int ElementosPorPagina { get; set; }
}

public sealed class BookingHrefDto
{
    [JsonPropertyName("href")]
    public string Href { get; set; } = string.Empty;
}

public sealed class BookingLinksItemDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = new();

    [JsonPropertyName("disponibilidad")]
    public BookingHrefDto Disponibilidad { get; set; } = new();
}

public sealed class BookingLinksListDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = new();

    [JsonPropertyName("next")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingHrefDto? Next { get; set; }

    [JsonPropertyName("prev")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingHrefDto? Prev { get; set; }
}

public sealed class BookingLocalizacionListaDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("direccion")]
    public string Direccion { get; set; } = string.Empty;
}

public sealed class BookingDisponibilidadRangoDto
{
    [JsonPropertyName("fechaRecogida")]
    public string FechaRecogida { get; set; } = string.Empty;

    [JsonPropertyName("fechaDevolucion")]
    public string FechaDevolucion { get; set; } = string.Empty;

    [JsonPropertyName("cantidadDias")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CantidadDias { get; set; }

    [JsonPropertyName("disponible")]
    public bool Disponible { get; set; }
}

public sealed class BookingPrecioDto
{
    [JsonPropertyName("precioBaseDia")]
    public decimal PrecioBaseDia { get; set; }

    [JsonPropertyName("subtotalVehiculo")]
    public decimal SubtotalVehiculo { get; set; }

    [JsonPropertyName("iva")]
    public decimal Iva { get; set; }

    [JsonPropertyName("total")]
    public decimal Total { get; set; }
}

public sealed class BookingVehiculoListaItemDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; set; }

    [JsonPropertyName("codigoInterno")]
    public string CodigoInterno { get; set; } = string.Empty;

    [JsonPropertyName("marca")]
    public string Marca { get; set; } = string.Empty;

    [JsonPropertyName("modelo")]
    public string Modelo { get; set; } = string.Empty;

    [JsonPropertyName("anio")]
    public int Anio { get; set; }

    [JsonPropertyName("color")]
    public string Color { get; set; } = string.Empty;

    [JsonPropertyName("imagenUrl")]
    public string? ImagenUrl { get; set; }

    [JsonPropertyName("transmision")]
    public string Transmision { get; set; } = string.Empty;

    [JsonPropertyName("combustible")]
    public string Combustible { get; set; } = string.Empty;

    [JsonPropertyName("capacidadPasajeros")]
    public int CapacidadPasajeros { get; set; }

    [JsonPropertyName("capacidadMaletas")]
    public int CapacidadMaletas { get; set; }

    [JsonPropertyName("numeroPuertas")]
    public int NumeroPuertas { get; set; }

    [JsonPropertyName("aireAcondicionado")]
    public bool AireAcondicionado { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("localizacion")]
    public BookingLocalizacionListaDto Localizacion { get; set; } = new();

    [JsonPropertyName("disponibilidad")]
    public BookingDisponibilidadRangoDto Disponibilidad { get; set; } = new();

    [JsonPropertyName("precio")]
    public BookingPrecioDto Precio { get; set; } = new();

    [JsonPropertyName("_links")]
    public BookingLinksItemDto Links { get; set; } = new();
}

public sealed class BookingVehiculosListaDataDto
{
    [JsonPropertyName("vehiculos")]
    public List<BookingVehiculoListaItemDto> Vehiculos { get; set; } = new();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; set; } = new();

    [JsonPropertyName("_links")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingLinksListDto? Links { get; set; }
}

public sealed class BookingMarcaDetalleDto
{
    [JsonPropertyName("idMarca")]
    public int IdMarca { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}

public sealed class BookingCategoriaDetalleDto
{
    [JsonPropertyName("idCategoria")]
    public int IdCategoria { get; set; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}

public sealed class BookingLocalizacionDetalleDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; set; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("direccion")]
    public string Direccion { get; set; } = string.Empty;
}

public sealed class BookingVehiculoDetalleDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; set; }

    [JsonPropertyName("codigoInterno")]
    public string CodigoInterno { get; set; } = string.Empty;

    [JsonPropertyName("marca")]
    public BookingMarcaDetalleDto Marca { get; set; } = new();

    [JsonPropertyName("categoria")]
    public BookingCategoriaDetalleDto Categoria { get; set; } = new();

    [JsonPropertyName("modelo")]
    public string Modelo { get; set; } = string.Empty;

    [JsonPropertyName("anio")]
    public int Anio { get; set; }

    [JsonPropertyName("color")]
    public string Color { get; set; } = string.Empty;

    [JsonPropertyName("imagenUrl")]
    public string? ImagenUrl { get; set; }

    [JsonPropertyName("transmision")]
    public string Transmision { get; set; } = string.Empty;

    [JsonPropertyName("combustible")]
    public string Combustible { get; set; } = string.Empty;

    [JsonPropertyName("capacidadPasajeros")]
    public int CapacidadPasajeros { get; set; }

    [JsonPropertyName("capacidadMaletas")]
    public int CapacidadMaletas { get; set; }

    [JsonPropertyName("numeroPuertas")]
    public int NumeroPuertas { get; set; }

    [JsonPropertyName("aireAcondicionado")]
    public bool AireAcondicionado { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("localizacion")]
    public BookingLocalizacionDetalleDto Localizacion { get; set; } = new();

    [JsonPropertyName("_links")]
    public BookingLinksItemDto Links { get; set; } = new();
}

public sealed class BookingVehiculoDetalleDataDto
{
    [JsonPropertyName("vehiculo")]
    public BookingVehiculoDetalleDto Vehiculo { get; set; } = new();
}

public sealed class BookingCategoriaListaItemDto
{
    [JsonPropertyName("idCategoria")]
    public int IdCategoria { get; set; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string? Descripcion { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;
}

public sealed class BookingCategoriasListaDataDto
{
    [JsonPropertyName("categorias")]
    public List<BookingCategoriaListaItemDto> Categorias { get; set; } = new();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; set; } = new();

    [JsonPropertyName("_links")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingLinksListDto? Links { get; set; }
}

public sealed class BookingExtraListaItemDto
{
    [JsonPropertyName("idExtra")]
    public int IdExtra { get; set; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string? Descripcion { get; set; }

    [JsonPropertyName("valorFijo")]
    public decimal ValorFijo { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;
}

public sealed class BookingExtrasListaDataDto
{
    [JsonPropertyName("extras")]
    public List<BookingExtraListaItemDto> Extras { get; set; } = new();
}

public sealed class BookingLocalizacionCiudadDto
{
    [JsonPropertyName("idCiudad")]
    public int IdCiudad { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}

public sealed class BookingLocalizacionItemLinksDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; set; } = new();
}

public sealed class BookingLocalizacionItemDto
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
    public BookingLocalizacionCiudadDto Ciudad { get; set; } = new();

    [JsonPropertyName("_links")]
    public BookingLocalizacionItemLinksDto Links { get; set; } = new();
}

public sealed class BookingLocalizacionesListaDataDto
{
    [JsonPropertyName("localizaciones")]
    public List<BookingLocalizacionItemDto> Localizaciones { get; set; } = new();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; set; } = new();

    [JsonPropertyName("_links")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingLinksListDto? Links { get; set; }
}

public sealed class BookingLocalizacionDetalleDataDto
{
    [JsonPropertyName("localizacion")]
    public BookingLocalizacionItemDto Localizacion { get; set; } = new();
}

public sealed class BookingDisponibilidadDataDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; set; }

    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; set; }

    [JsonPropertyName("disponibilidad")]
    public BookingDisponibilidadRangoDto Disponibilidad { get; set; } = new();
}
