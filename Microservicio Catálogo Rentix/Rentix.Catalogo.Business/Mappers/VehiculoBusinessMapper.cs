using Rentix.Catalogo.Business.DTOs.Vehiculo;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.Business.Mappers;

public static class VehiculoBusinessMapper
{
    public static VehiculoResponse ToResponse(this VehiculoDataModel m) => new()
    {
        IdVehiculo = m.IdVehiculo,
        VehiculoGuid = m.VehiculoGuid,
        CodigoInternoVehiculo = m.CodigoInternoVehiculo,
        PlacaVehiculo = m.PlacaVehiculo,
        ImagenVehiculo = m.ImagenVehiculo,
        IdMarca = m.IdMarca,
        NombreMarca = m.NombreMarca,
        IdCategoria = m.IdCategoria,
        NombreCategoria = m.NombreCategoria,
        CodigoCategoria = m.CodigoCategoria,
        LocalizacionActual = m.LocalizacionActual,
        NombreLocalizacion = null,
        ModeloVehiculo = m.ModeloVehiculo,
        AñoFabricacion = m.AnioFabricacion,
        ColorVehiculo = m.ColorVehiculo,
        TipoCombustible = m.TipoCombustible,
        TipoTransmision = m.TipoTransmision,
        CapacidadPasajeros = m.CapacidadPasajeros,
        CapacidadMaletas = m.CapacidadMaletas,
        NumeroPuertas = m.NumeroPuertas,
        PrecioBaseDia = m.PrecioBaseDia,
        KilometrajeActual = m.KilometrajeActual,
        ObservacionesGenerales = m.ObservacionesGenerales,
        EstadoVehiculo = m.EstadoVehiculo,
        EsEliminado = m.EsEliminado,
        FechaRegistroUtc = m.FechaRegistroUtc
    };

    public static VehiculoDataModel ToDataModel(this CrearVehiculoRequest r) => new()
    {
        PlacaVehiculo = r.PlacaVehiculo,
        ImagenVehiculo = r.ImagenVehiculo,
        CodigoInternoVehiculo = r.CodigoInternoVehiculo,
        IdMarca = r.IdMarca,
        IdCategoria = r.IdCategoria,
        LocalizacionActual = r.LocalizacionActual,
        ModeloVehiculo = r.ModeloVehiculo,
        AnioFabricacion = r.AñoFabricacion,
        ColorVehiculo = r.ColorVehiculo,
        TipoCombustible = r.TipoCombustible,
        TipoTransmision = r.TipoTransmision,
        CapacidadPasajeros = r.CapacidadPasajeros,
        CapacidadMaletas = r.CapacidadMaletas,
        NumeroPuertas = r.NumeroPuertas,
        PrecioBaseDia = r.PrecioBaseDia,
        KilometrajeActual = r.KilometrajeActual,
        ObservacionesGenerales = r.ObservacionesGenerales,
        CreadoPorUsuario = r.CreadoPorUsuario.Trim(),
        OrigenRegistro = r.OrigenRegistro.Trim(),
        EstadoVehiculo = string.Empty,
        EsEliminado = false
    };

    public static VehiculoDataModel ToDataModel(this ActualizarVehiculoRequest r) => new()
    {
        IdVehiculo = r.IdVehiculo,
        PlacaVehiculo = r.PlacaVehiculo,
        ImagenVehiculo = r.ImagenVehiculo,
        IdMarca = r.IdMarca,
        IdCategoria = r.IdCategoria,
        LocalizacionActual = r.LocalizacionActual,
        ModeloVehiculo = r.ModeloVehiculo,
        AnioFabricacion = r.AñoFabricacion,
        ColorVehiculo = r.ColorVehiculo,
        TipoCombustible = r.TipoCombustible,
        TipoTransmision = r.TipoTransmision,
        CapacidadPasajeros = r.CapacidadPasajeros,
        CapacidadMaletas = r.CapacidadMaletas,
        NumeroPuertas = r.NumeroPuertas,
        PrecioBaseDia = r.PrecioBaseDia,
        KilometrajeActual = r.KilometrajeActual,
        ObservacionesGenerales = r.ObservacionesGenerales,
        EstadoVehiculo = r.EstadoVehiculo,
        CreadoPorUsuario = string.Empty,
        OrigenRegistro = string.Empty,
        EsEliminado = false,
        CodigoInternoVehiculo = string.Empty
    };

    public static VehiculoFiltroDataModel ToDataModel(this VehiculoFiltroRequest r) => new()
    {
        Parametro = r.Parametro,
        PlacaVehiculo = r.PlacaVehiculo,
        CodigoInternoVehiculo = r.CodigoInternoVehiculo,
        IdMarca = r.IdMarca,
        IdCategoria = r.IdCategoria,
        LocalizacionActual = r.LocalizacionActual,
        EstadoVehiculo = r.EstadoVehiculo,
        TipoCombustible = r.TipoCombustible,
        TipoTransmision = r.TipoTransmision,
        SoloActivos = r.SoloActivos,
        InactivosAlFinal = r.InactivosAlFinal,
        PageNumber = r.PageNumber,
        PageSize = r.PageSize,
        SortPrecio = r.SortPrecio
    };
}
