using System.Text.Json.Serialization;

namespace Rentix.Catalogo.Business.DTOs.Booking;

public static class BookingContractPaths
{
    public const string Base = "/api/v2/booking";
}

public sealed class BookingPaginacionDto
{
    [JsonPropertyName("paginaActual")]
    public int PaginaActual { get; init; }

    [JsonPropertyName("totalPaginas")]
    public int TotalPaginas { get; init; }

    [JsonPropertyName("totalElementos")]
    public int TotalElementos { get; init; }

    [JsonPropertyName("elementosPorPagina")]
    public int ElementosPorPagina { get; init; }
}

public sealed class BookingHrefDto
{
    [JsonPropertyName("href")]
    public string Href { get; init; } = string.Empty;
}

public sealed class BookingLinksItemDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; init; } = null!;

    [JsonPropertyName("disponibilidad")]
    public BookingHrefDto Disponibilidad { get; init; } = null!;
}

public sealed class BookingLinksListDto
{
    [JsonPropertyName("self")]
    public BookingHrefDto Self { get; init; } = null!;

    [JsonPropertyName("next")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingHrefDto? Next { get; init; }

    [JsonPropertyName("prev")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingHrefDto? Prev { get; init; }
}

public sealed class BookingLocalizacionListaDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; init; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [JsonPropertyName("direccion")]
    public string Direccion { get; init; } = string.Empty;
}

/// <summary>
/// Rango de fechas en respuesta E1. <see cref="Disponible"/> = elegibilidad de catálogo; calendario real vía E3.
/// </summary>
public sealed class BookingDisponibilidadRangoDto
{
    [JsonPropertyName("fechaRecogida")]
    public string FechaRecogida { get; init; } = string.Empty;

    [JsonPropertyName("fechaDevolucion")]
    public string FechaDevolucion { get; init; } = string.Empty;

    [JsonPropertyName("cantidadDias")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CantidadDias { get; init; }

    /// <summary>E1: candidato en catálogo. No sustituye GET .../reservas/{id}/disponibilidad (E3).</summary>
    [JsonPropertyName("disponible")]
    public bool Disponible { get; init; }
}

public sealed class BookingPrecioDto
{
    [JsonPropertyName("precioBaseDia")]
    public decimal PrecioBaseDia { get; init; }

    [JsonPropertyName("subtotalVehiculo")]
    public decimal SubtotalVehiculo { get; init; }

    [JsonPropertyName("iva")]
    public decimal Iva { get; init; }

    [JsonPropertyName("total")]
    public decimal Total { get; init; }
}

public sealed class BookingVehiculoListaItemDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; init; }

    [JsonPropertyName("codigoInterno")]
    public string CodigoInterno { get; init; } = string.Empty;

    [JsonPropertyName("marca")]
    public string Marca { get; init; } = string.Empty;

    [JsonPropertyName("modelo")]
    public string Modelo { get; init; } = string.Empty;

    [JsonPropertyName("anio")]
    public int Anio { get; init; }

    [JsonPropertyName("color")]
    public string Color { get; init; } = string.Empty;

    [JsonPropertyName("imagenUrl")]
    public string? ImagenUrl { get; init; }

    [JsonPropertyName("transmision")]
    public string Transmision { get; init; } = string.Empty;

    [JsonPropertyName("combustible")]
    public string Combustible { get; init; } = string.Empty;

    [JsonPropertyName("capacidadPasajeros")]
    public int CapacidadPasajeros { get; init; }

    [JsonPropertyName("capacidadMaletas")]
    public int CapacidadMaletas { get; init; }

    [JsonPropertyName("numeroPuertas")]
    public int NumeroPuertas { get; init; }

    [JsonPropertyName("aireAcondicionado")]
    public bool AireAcondicionado { get; init; }

    [JsonPropertyName("estado")]
    public string Estado { get; init; } = string.Empty;

    [JsonPropertyName("localizacion")]
    public BookingLocalizacionListaDto Localizacion { get; init; } = null!;

    [JsonPropertyName("disponibilidad")]
    public BookingDisponibilidadRangoDto Disponibilidad { get; init; } = null!;

    [JsonPropertyName("precio")]
    public BookingPrecioDto Precio { get; init; } = null!;

    [JsonPropertyName("_links")]
    public BookingLinksItemDto Links { get; init; } = null!;
}

public sealed class BookingVehiculosListaDataDto
{
    [JsonPropertyName("vehiculos")]
    public IReadOnlyList<BookingVehiculoListaItemDto> Vehiculos { get; init; } = Array.Empty<BookingVehiculoListaItemDto>();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; init; } = null!;

    [JsonPropertyName("_links")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingLinksListDto? Links { get; set; }
}

public sealed class BookingMarcaDetalleDto
{
    [JsonPropertyName("idMarca")]
    public int IdMarca { get; init; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;
}

public sealed class BookingCategoriaDetalleDto
{
    [JsonPropertyName("idCategoria")]
    public int IdCategoria { get; init; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; init; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;
}

public sealed class BookingLocalizacionDetalleDto
{
    [JsonPropertyName("idLocalizacion")]
    public int IdLocalizacion { get; init; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; init; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [JsonPropertyName("direccion")]
    public string Direccion { get; init; } = string.Empty;
}

public sealed class BookingVehiculoDetalleDto
{
    [JsonPropertyName("idVehiculo")]
    public int IdVehiculo { get; init; }

    [JsonPropertyName("codigoInterno")]
    public string CodigoInterno { get; init; } = string.Empty;

    [JsonPropertyName("marca")]
    public BookingMarcaDetalleDto Marca { get; init; } = null!;

    [JsonPropertyName("categoria")]
    public BookingCategoriaDetalleDto Categoria { get; init; } = null!;

    [JsonPropertyName("modelo")]
    public string Modelo { get; init; } = string.Empty;

    [JsonPropertyName("anio")]
    public int Anio { get; init; }

    [JsonPropertyName("color")]
    public string Color { get; init; } = string.Empty;

    [JsonPropertyName("imagenUrl")]
    public string? ImagenUrl { get; init; }

    [JsonPropertyName("transmision")]
    public string Transmision { get; init; } = string.Empty;

    [JsonPropertyName("combustible")]
    public string Combustible { get; init; } = string.Empty;

    [JsonPropertyName("capacidadPasajeros")]
    public int CapacidadPasajeros { get; init; }

    [JsonPropertyName("capacidadMaletas")]
    public int CapacidadMaletas { get; init; }

    [JsonPropertyName("numeroPuertas")]
    public int NumeroPuertas { get; init; }

    [JsonPropertyName("aireAcondicionado")]
    public bool AireAcondicionado { get; init; }

    [JsonPropertyName("estado")]
    public string Estado { get; init; } = string.Empty;

    [JsonPropertyName("localizacion")]
    public BookingLocalizacionDetalleDto Localizacion { get; init; } = null!;

    [JsonPropertyName("_links")]
    public BookingLinksItemDto Links { get; init; } = null!;
}

public sealed class BookingVehiculoDetalleDataDto
{
    [JsonPropertyName("vehiculo")]
    public BookingVehiculoDetalleDto Vehiculo { get; init; } = null!;
}

public sealed class BookingCategoriaListaItemDto
{
    [JsonPropertyName("idCategoria")]
    public int IdCategoria { get; init; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; init; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string? Descripcion { get; init; }

    [JsonPropertyName("estado")]
    public string Estado { get; init; } = string.Empty;
}

public sealed class BookingCategoriasListaDataDto
{
    [JsonPropertyName("categorias")]
    public IReadOnlyList<BookingCategoriaListaItemDto> Categorias { get; init; } = Array.Empty<BookingCategoriaListaItemDto>();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; init; } = null!;

    [JsonPropertyName("_links")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingLinksListDto? Links { get; set; }
}

public sealed class BookingExtraListaItemDto
{
    [JsonPropertyName("idExtra")]
    public int IdExtra { get; init; }

    [JsonPropertyName("codigo")]
    public string Codigo { get; init; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string Descripcion { get; init; } = string.Empty;

    [JsonPropertyName("valorFijo")]
    public decimal ValorFijo { get; init; }

    [JsonPropertyName("estado")]
    public string Estado { get; init; } = string.Empty;
}

public sealed class BookingExtrasListaDataDto
{
    [JsonPropertyName("extras")]
    public IReadOnlyList<BookingExtraListaItemDto> Extras { get; init; } = Array.Empty<BookingExtraListaItemDto>();

    [JsonPropertyName("paginacion")]
    public BookingPaginacionDto Paginacion { get; init; } = null!;

    [JsonPropertyName("_links")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingLinksListDto? Links { get; set; }
}
