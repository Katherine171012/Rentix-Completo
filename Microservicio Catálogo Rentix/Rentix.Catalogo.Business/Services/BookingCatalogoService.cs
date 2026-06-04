using System.Globalization;
using Rentix.Catalogo.Business.DTOs.Booking;
using Rentix.Catalogo.Business.DTOs.Vehiculo;
using Rentix.Catalogo.Business.Exceptions;
using Rentix.Catalogo.Business.Integrations;
using Rentix.Catalogo.Business.Interfaces;
using Rentix.Catalogo.DataAccess.Constants;

namespace Rentix.Catalogo.Business.Services;

/// <summary>
/// Booking V2 — catálogo (endpoints 1, 2, 6, 7).
/// En E1, <c>disponibilidad.disponible</c> no consulta reservas; ver <see cref="Constants.BookingContratoNotas.E1DisponibleSoloCatalogo"/>.
/// La verificación en tiempo real es E3 (MS.Reservas).
/// </summary>
public sealed class BookingCatalogoService : IBookingCatalogoService
{
    private const decimal IvaPorcentaje = 0.15m;

    private readonly IVehiculoService _vehiculos;
    private readonly ICategoriaVehiculoService _categorias;
    private readonly IMarcaVehiculoService _marcas;
    private readonly IExtraService _extras;
    private readonly ILocalizacionesBookingLookup _localizaciones;

    public BookingCatalogoService(
        IVehiculoService vehiculos,
        ICategoriaVehiculoService categorias,
        IMarcaVehiculoService marcas,
        IExtraService extras,
        ILocalizacionesBookingLookup localizaciones)
    {
        _vehiculos = vehiculos;
        _categorias = categorias;
        _marcas = marcas;
        _extras = extras;
        _localizaciones = localizaciones;
    }

    /// <inheritdoc />
    /// <remarks>
    /// E1: listado de candidatos. <c>disponibilidad.disponible</c> = elegible en catálogo únicamente.
    /// Obligatorio llamar E3 (Reservas) antes de confirmar reserva. Ver <see cref="Constants.BookingContratoNotas"/>.
    /// </remarks>
    public async Task<BookingVehiculosListaDataDto> BuscarVehiculosAsync(
        BookingVehiculosBusquedaParametro parametros,
        CancellationToken cancellationToken = default)
    {
        var (page, limit) = NormalizarPaginacion(parametros.Page, parametros.Limit, maxLimit: 100, defaultLimit: 20);

        if (parametros.IdLocalizacion <= 0)
            throw new ValidationException("Parámetros inválidos o faltantes", new[] { "idLocalizacion es requerido y debe ser mayor que cero." });

        var sort = string.IsNullOrWhiteSpace(parametros.Sort) ? "precio_asc" : parametros.Sort.Trim().ToLowerInvariant();
        if (sort is not ("precio_asc" or "precio_desc"))
        {
            throw new ValidationException(
                "Parámetros inválidos o faltantes",
                new[] { "sort debe ser precio_asc o precio_desc." });
        }

        if (!TryParseFechaContrato(parametros.FechaRecogidaRaw, out var fechaRecogida))
            throw new ValidationException("Parámetros inválidos o faltantes", new[] { "fechaRecogida es requerida y debe ser una fecha-hora ISO 8601 válida." });

        if (!TryParseFechaContrato(parametros.FechaDevolucionRaw, out var fechaDevolucion))
            throw new ValidationException("Parámetros inválidos o faltantes", new[] { "fechaDevolucion es requerida y debe ser una fecha-hora ISO 8601 válida." });

        if (fechaDevolucion <= fechaRecogida)
            throw new ValidationException("Parámetros inválidos o faltantes", new[] { "fechaDevolucion debe ser posterior a fechaRecogida." });

        int? idCategoria = null;
        if (!string.IsNullOrWhiteSpace(parametros.NombreCategoria))
        {
            idCategoria = await ResolverIdCategoriaPorNombreAsync(parametros.NombreCategoria.Trim(), cancellationToken);
            if (idCategoria == null)
                throw new ValidationException("Parámetros inválidos o faltantes", new[] { "nombreCategoria no coincide con ninguna categoría activa." });
        }

        int? idMarca = null;
        if (!string.IsNullOrWhiteSpace(parametros.NombreMarca))
        {
            idMarca = await ResolverIdMarcaPorNombreAsync(parametros.NombreMarca.Trim(), cancellationToken);
            if (idMarca == null)
                throw new ValidationException("Parámetros inválidos o faltantes", new[] { "nombreMarca no coincide con ninguna marca activa." });
        }

        string? tipoTransmisionFiltro = null;
        if (!string.IsNullOrWhiteSpace(parametros.Transmision))
        {
            var t = parametros.Transmision.Trim().ToUpperInvariant();
            if (t is not ("AUTOMATICA" or "MANUAL"))
                throw new ValidationException("Parámetros inválidos o faltantes", new[] { "transmision debe ser AUTOMATICA o MANUAL." });
            tipoTransmisionFiltro = t;
        }

        var dias = CalcularCantidadDiasRenta(fechaRecogida, fechaDevolucion);

        var filtro = new VehiculoFiltroRequest
        {
            LocalizacionActual = parametros.IdLocalizacion,
            SoloActivos = true,
            InactivosAlFinal = false,
            IdCategoria = idCategoria,
            IdMarca = idMarca,
            TipoTransmision = tipoTransmisionFiltro,
            PageNumber = page,
            PageSize = limit,
            SortPrecio = sort
        };

        var paged = await _vehiculos.BuscarVehiculosAsync(filtro, cancellationToken);
        if (paged.TotalRecords == 0)
            throw new NotFoundException("No se encontraron vehículos con esos criterios.");

        var fechaRecogidaIso = FormatearIsoZ(fechaRecogida);
        var fechaDevolucionIso = FormatearIsoZ(fechaDevolucion);

        var localizaciones = await CargarLocalizacionesAsync(
            paged.Items.Select(v => v.LocalizacionActual),
            cancellationToken);

        var items = paged.Items
            .Select(v => MapVehiculoListaItem(v, fechaRecogidaIso, fechaDevolucionIso, dias, localizaciones))
            .ToList();

        var paginacion = new BookingPaginacionDto
        {
            PaginaActual = paged.PageNumber,
            TotalPaginas = CalcularTotalPaginas(paged.TotalRecords, paged.PageSize),
            TotalElementos = (int)Math.Min(paged.TotalRecords, int.MaxValue),
            ElementosPorPagina = paged.PageSize
        };

        return new BookingVehiculosListaDataDto
        {
            Vehiculos = items,
            Paginacion = paginacion
        };
    }

    public async Task<BookingVehiculoDetalleDataDto> ObtenerVehiculoDetalleAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        VehiculoResponse v;
        try
        {
            v = await _vehiculos.ObtenerPorIdAsync(idVehiculo, cancellationToken);
        }
        catch (NotFoundException)
        {
            throw new NotFoundException("Vehículo no encontrado.");
        }
        var locDetalle = await ResolverLocalizacionAsync(v.LocalizacionActual, cancellationToken);

        var dto = new BookingVehiculoDetalleDto
        {
            IdVehiculo = v.IdVehiculo,
            CodigoInterno = v.CodigoInternoVehiculo,
            Marca = new BookingMarcaDetalleDto { IdMarca = v.IdMarca, Nombre = v.NombreMarca ?? string.Empty },
            Categoria = new BookingCategoriaDetalleDto
            {
                IdCategoria = v.IdCategoria,
                Codigo = v.CodigoCategoria ?? string.Empty,
                Nombre = v.NombreCategoria ?? string.Empty
            },
            Modelo = v.ModeloVehiculo,
            Anio = v.AñoFabricacion,
            Color = v.ColorVehiculo,
            ImagenUrl = v.ImagenVehiculo,
            Transmision = NormalizarTransmisionContrato(v.TipoTransmision),
            Combustible = NormalizarCombustibleContrato(v.TipoCombustible),
            CapacidadPasajeros = v.CapacidadPasajeros,
            CapacidadMaletas = v.CapacidadMaletas,
            NumeroPuertas = v.NumeroPuertas,
            AireAcondicionado = true,
            Estado = v.EstadoVehiculo,
            Localizacion = locDetalle,
            Links = CrearLinksVehiculo(idVehiculo)
        };

        return new BookingVehiculoDetalleDataDto { Vehiculo = dto };
    }

    public async Task<BookingCategoriasListaDataDto> ListarCategoriasAsync(int page, int limit, CancellationToken cancellationToken = default)
    {
        var (pageNorm, limitNorm) = NormalizarPaginacion(page, limit, maxLimit: 100, defaultLimit: 50);
        var todas = (await _categorias.ListarCategoriasAsync(soloActivos: true, cancellationToken))
            .Where(c => !c.EsEliminado && CatalogoEstados.EsActivo(c.EstadoCategoria))
            .OrderBy(c => c.NombreCategoria)
            .ToList();

        var paginado = PaginarEnMemoria(todas, pageNorm, limitNorm, mapear: c => new BookingCategoriaListaItemDto
        {
            IdCategoria = c.IdCategoria,
            Codigo = c.CodigoCategoria,
            Nombre = c.NombreCategoria,
            Descripcion = c.DescripcionCategoria,
            Estado = c.EstadoCategoria
        });

        return new BookingCategoriasListaDataDto
        {
            Categorias = paginado.Items,
            Paginacion = paginado.Paginacion
        };
    }

    public async Task<BookingExtrasListaDataDto> ListarExtrasAsync(int page, int limit, CancellationToken cancellationToken = default)
    {
        var (pageNorm, limitNorm) = NormalizarPaginacion(page, limit, maxLimit: 100, defaultLimit: 50);
        var todas = (await _extras.ListarExtrasAsync(soloActivos: true, cancellationToken))
            .Where(e => !e.EsEliminado && CatalogoEstados.EsActivo(e.EstadoExtra))
            .OrderBy(e => e.NombreExtra)
            .ToList();

        var paginado = PaginarEnMemoria(todas, pageNorm, limitNorm, mapear: e => new BookingExtraListaItemDto
        {
            IdExtra = e.IdExtra,
            Codigo = e.CodigoExtra,
            Nombre = e.NombreExtra,
            Descripcion = e.DescripcionExtra,
            ValorFijo = e.ValorFijo,
            Estado = e.EstadoExtra
        });

        return new BookingExtrasListaDataDto
        {
            Extras = paginado.Items,
            Paginacion = paginado.Paginacion
        };
    }

    private async Task<int?> ResolverIdCategoriaPorNombreAsync(string nombre, CancellationToken cancellationToken)
    {
        var list = await _categorias.ListarCategoriasAsync(soloActivos: true, cancellationToken);
        var match = list.FirstOrDefault(c =>
            !c.EsEliminado &&
            CatalogoEstados.EsActivo(c.EstadoCategoria) &&
            string.Equals(c.NombreCategoria, nombre, StringComparison.OrdinalIgnoreCase));
        return match?.IdCategoria;
    }

    private async Task<int?> ResolverIdMarcaPorNombreAsync(string nombre, CancellationToken cancellationToken)
    {
        var list = await _marcas.ListarMarcasAsync(soloActivos: true, cancellationToken);
        var match = list.FirstOrDefault(m =>
            !m.EsEliminado &&
            CatalogoEstados.EsActivo(m.EstadoMarca) &&
            string.Equals(m.NombreMarca, nombre, StringComparison.OrdinalIgnoreCase));
        return match?.IdMarca;
    }

    private static (int PageNumber, int PageSize) NormalizarPaginacion(int page, int limit, int maxLimit, int defaultLimit)
    {
        var pageNorm = page < 1 ? 1 : page;
        var lim = limit < 1 ? defaultLimit : limit;
        if (lim > maxLimit)
            throw new ValidationException("Parámetros de Paginación Inválidos", new[] { $"limit no puede ser mayor que {maxLimit}." });

        return (pageNorm, lim);
    }

    private static (IReadOnlyList<TDto> Items, BookingPaginacionDto Paginacion) PaginarEnMemoria<TSource, TDto>(
        IReadOnlyList<TSource> source,
        int pageNumber,
        int pageSize,
        Func<TSource, TDto> mapear)
    {
        var total = source.Count;
        var totalPaginas = CalcularTotalPaginas(total, pageSize);
        var skip = (pageNumber - 1) * pageSize;
        var items = source.Skip(skip).Take(pageSize).Select(mapear).ToList();
        var pag = new BookingPaginacionDto
        {
            PaginaActual = pageNumber,
            TotalPaginas = totalPaginas,
            TotalElementos = total,
            ElementosPorPagina = pageSize
        };
        return (items, pag);
    }

    private BookingVehiculoListaItemDto MapVehiculoListaItem(
        VehiculoResponse v,
        string fechaRecogidaIso,
        string fechaDevolucionIso,
        int dias,
        IReadOnlyDictionary<int, LocalizacionBookingSnapshot> localizaciones)
    {
        var precio = CalcularPrecio(v.PrecioBaseDia, dias);
        localizaciones.TryGetValue(v.LocalizacionActual, out var loc);
        return new BookingVehiculoListaItemDto
        {
            IdVehiculo = v.IdVehiculo,
            CodigoInterno = v.CodigoInternoVehiculo,
            Marca = v.NombreMarca ?? string.Empty,
            Modelo = v.ModeloVehiculo,
            Anio = v.AñoFabricacion,
            Color = v.ColorVehiculo,
            ImagenUrl = v.ImagenVehiculo,
            Transmision = NormalizarTransmisionContrato(v.TipoTransmision),
            Combustible = NormalizarCombustibleContrato(v.TipoCombustible),
            CapacidadPasajeros = v.CapacidadPasajeros,
            CapacidadMaletas = v.CapacidadMaletas,
            NumeroPuertas = v.NumeroPuertas,
            AireAcondicionado = true,
            Estado = v.EstadoVehiculo,
            Localizacion = new BookingLocalizacionListaDto
            {
                IdLocalizacion = v.LocalizacionActual,
                Nombre = loc?.Nombre ?? v.NombreLocalizacion ?? string.Empty,
                Direccion = loc?.Direccion ?? string.Empty
            },
            Disponibilidad = new BookingDisponibilidadRangoDto
            {
                FechaRecogida = fechaRecogidaIso,
                FechaDevolucion = fechaDevolucionIso,
                CantidadDias = dias,
                // Elegibilidad de catálogo (activo, no eliminado). No implica calendario libre; E3 es obligatorio antes de E8.
                Disponible = EsCandidatoElegibleCatalogoE1(v)
            },
            Precio = precio,
            Links = CrearLinksVehiculo(v.IdVehiculo)
        };
    }

    private async Task<IReadOnlyDictionary<int, LocalizacionBookingSnapshot>> CargarLocalizacionesAsync(
        IEnumerable<int> idsLocalizacion,
        CancellationToken cancellationToken)
    {
        var resultado = new Dictionary<int, LocalizacionBookingSnapshot>();
        foreach (var id in idsLocalizacion.Where(i => i > 0).Distinct())
        {
            var loc = await _localizaciones.ObtenerPorIdAsync(id, cancellationToken);
            if (loc is not null)
                resultado[id] = loc;
        }

        return resultado;
    }

    private async Task<BookingLocalizacionDetalleDto> ResolverLocalizacionAsync(
        int idLocalizacion,
        CancellationToken cancellationToken)
    {
        var loc = await _localizaciones.ObtenerPorIdAsync(idLocalizacion, cancellationToken);
        return new BookingLocalizacionDetalleDto
        {
            IdLocalizacion = idLocalizacion,
            Codigo = loc?.Codigo ?? string.Empty,
            Nombre = loc?.Nombre ?? string.Empty,
            Direccion = loc?.Direccion ?? string.Empty
        };
    }

    /// <summary>
    /// Candidato E1: activo en catálogo. La disponibilidad contra reservas la resuelve E3 (MS.Reservas / Bus).
    /// </summary>
    private static bool EsCandidatoElegibleCatalogoE1(VehiculoResponse v) =>
        VehiculoEstados.EsActivo(v.EstadoVehiculo) && !v.EsEliminado;

    private static BookingLinksItemDto CrearLinksVehiculo(int idVehiculo) => new()
    {
        Self = new BookingHrefDto { Href = $"{BookingContractPaths.Base}/vehiculos/{idVehiculo}" },
        Disponibilidad = new BookingHrefDto { Href = $"{BookingContractPaths.Base}/reservas/{idVehiculo}/disponibilidad" }
    };

    private static BookingPrecioDto CalcularPrecio(decimal precioBaseDia, int dias)
    {
        var subtotal = Math.Round(precioBaseDia * dias, 2, MidpointRounding.AwayFromZero);
        var iva = Math.Round(subtotal * IvaPorcentaje, 2, MidpointRounding.AwayFromZero);
        var total = Math.Round(subtotal + iva, 2, MidpointRounding.AwayFromZero);
        return new BookingPrecioDto
        {
            PrecioBaseDia = precioBaseDia,
            SubtotalVehiculo = subtotal,
            Iva = iva,
            Total = total
        };
    }

    private static int CalcularCantidadDiasRenta(DateTimeOffset inicio, DateTimeOffset fin)
    {
        var d = (fin.Date - inicio.Date).Days;
        return d <= 0 ? 1 : d;
    }

    private static int CalcularTotalPaginas(long totalRecords, int pageSize)
    {
        if (pageSize <= 0)
            return 0;
        return (int)Math.Ceiling(totalRecords / (double)pageSize);
    }

    private static bool TryParseFechaContrato(string? raw, out DateTimeOffset fecha)
    {
        fecha = default;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        if (DateTimeOffset.TryParse(raw.Trim(), out fecha))
            return true;

        return false;
    }

    private static string FormatearIsoZ(DateTimeOffset dto) =>
        dto.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "Z";

    private static string NormalizarTransmisionContrato(string? tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            return string.Empty;
        var u = tipo.Trim().ToUpperInvariant().Replace(" ", "").Replace("_", "");
        if (u is "MANUAL" or "M")
            return "MANUAL";
        if (u is "AUTOMATICA" or "AUTOMATICO" or "A")
            return "AUTOMATICA";
        if (u.Contains("MANUAL", StringComparison.Ordinal))
            return "MANUAL";
        if (u.Contains("AUT", StringComparison.Ordinal))
            return "AUTOMATICA";
        return u;
    }

    private static string NormalizarCombustibleContrato(string? tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            return string.Empty;
        return tipo.Trim().ToUpperInvariant().Replace(" ", "_");
    }
}
