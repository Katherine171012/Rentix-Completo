using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Mappers;

public static class VehiculoDataMapper
{
    public static VehiculoDataModel ToDataModel(VehiculoEntity v) => new()
    {
        IdVehiculo = v.IdVehiculo,
        VehiculoGuid = v.VehiculoGuid,
        CodigoInternoVehiculo = v.CodigoInternoVehiculo,
        PlacaVehiculo = v.PlacaVehiculo,
        ImagenVehiculo = v.ImagenReferencialUrl,
        IdMarca = v.IdMarca,
        IdCategoria = v.IdCategoria,
        LocalizacionActual = v.LocalizacionActual,
        ModeloVehiculo = v.ModeloVehiculo,
        AnioFabricacion = v.AnioFabricacion,
        ColorVehiculo = v.ColorVehiculo,
        TipoCombustible = v.TipoCombustible,
        TipoTransmision = v.TipoTransmision,
        CapacidadPasajeros = v.CapacidadPasajeros,
        CapacidadMaletas = v.CapacidadMaletas,
        NumeroPuertas = v.NumeroPuertas,
        PrecioBaseDia = v.PrecioBaseDia,
        KilometrajeActual = v.KilometrajeActual,
        ObservacionesGenerales = v.ObservacionesGenerales,
        EstadoVehiculo = v.EstadoVehiculo,
        EsEliminado = v.EsEliminado,
        OrigenRegistro = v.OrigenRegistro,
        CreadoPorUsuario = v.CreadoPorUsuario,
        FechaRegistroUtc = v.FechaRegistroUtc,
        NombreMarca = v.Marca?.NombreMarca,
        NombreCategoria = v.Categoria?.NombreCategoria,
        CodigoCategoria = v.Categoria?.CodigoCategoria
    };

    public static VehiculoEntity ToEntity(VehiculoDataModel m) => new()
    {
        IdVehiculo = m.IdVehiculo,
        VehiculoGuid = m.VehiculoGuid,
        CodigoInternoVehiculo = m.CodigoInternoVehiculo,
        PlacaVehiculo = m.PlacaVehiculo,
        ImagenReferencialUrl = m.ImagenVehiculo,
        IdMarca = m.IdMarca,
        IdCategoria = m.IdCategoria,
        LocalizacionActual = m.LocalizacionActual,
        ModeloVehiculo = m.ModeloVehiculo,
        AnioFabricacion = m.AnioFabricacion,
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
        OrigenRegistro = m.OrigenRegistro,
        CreadoPorUsuario = m.CreadoPorUsuario
    };
}
