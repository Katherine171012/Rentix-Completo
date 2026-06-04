using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class VehiculoDataMapper
    {
        public static VehiculoDataModel ToDataModel(VehiculoEntity entity) => new()
        {
            IdVehiculo = entity.IdVehiculo,
            VehiculoGuid = entity.VehiculoGuid,
            CodigoInternoVehiculo = entity.CodigoInternoVehiculo,
            PlacaVehiculo = entity.PlacaVehiculo,
            ImagenVehiculo = entity.ImagenVehiculo,
            IdMarca = entity.IdMarca,
            NombreMarca = entity.Marca?.NombreMarca,
            IdCategoria = entity.IdCategoria,
            NombreCategoria = entity.Categoria?.NombreCategoria,
            LocalizacionActual = entity.LocalizacionActual,
            NombreLocalizacion = entity.Localizacion?.NombreLocalizacion,
            ModeloVehiculo = entity.ModeloVehiculo,
            AñoFabricacion = entity.AñoFabricacion,
            ColorVehiculo = entity.ColorVehiculo,
            TipoCombustible = entity.TipoCombustible,
            TipoTransmision = entity.TipoTransmision,
            CapacidadPasajeros = entity.CapacidadPasajeros,
            CapacidadMaletas = entity.CapacidadMaletas,
            NumeroPuertas = entity.NumeroPuertas,
            PrecioBaseDia = entity.PrecioBaseDia,
            KilometrajeActual = entity.KilometrajeActual,
            EstadoVehiculo = entity.EstadoVehiculo,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            OrigenRegistro = entity.OrigenRegistro
        };

        public static VehiculoEntity ToEntity(VehiculoDataModel model) => new()
        {
            IdVehiculo = model.IdVehiculo,
            VehiculoGuid = model.VehiculoGuid,
            CodigoInternoVehiculo = model.CodigoInternoVehiculo,
            PlacaVehiculo = model.PlacaVehiculo,
            ImagenVehiculo = model.ImagenVehiculo,
            IdMarca = model.IdMarca,
            IdCategoria = model.IdCategoria,
            LocalizacionActual = model.LocalizacionActual,
            ModeloVehiculo = model.ModeloVehiculo,
            AñoFabricacion = model.AñoFabricacion,
            ColorVehiculo = model.ColorVehiculo,
            TipoCombustible = model.TipoCombustible,
            TipoTransmision = model.TipoTransmision,
            CapacidadPasajeros = model.CapacidadPasajeros,
            CapacidadMaletas = model.CapacidadMaletas,
            NumeroPuertas = model.NumeroPuertas,
            PrecioBaseDia = model.PrecioBaseDia,
            KilometrajeActual = model.KilometrajeActual,
            EstadoVehiculo = model.EstadoVehiculo,
            EsEliminado = model.EsEliminado,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            OrigenRegistro = model.OrigenRegistro
        };
    }
}
