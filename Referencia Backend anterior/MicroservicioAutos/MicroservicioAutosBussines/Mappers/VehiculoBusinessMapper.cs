using MicroservicioAutosBusiness.DTOs.Vehiculo;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class VehiculoBusinessMapper
    {
        public static VehiculoResponse ToResponse(this VehiculoDataModel model)
        {
            return new VehiculoResponse
            {
                IdVehiculo = model.IdVehiculo,
                VehiculoGuid = model.VehiculoGuid,
                CodigoInternoVehiculo = model.CodigoInternoVehiculo,
                PlacaVehiculo = model.PlacaVehiculo,
                ImagenVehiculo = model.ImagenVehiculo,
                IdMarca = model.IdMarca,
                NombreMarca = model.NombreMarca,
                IdCategoria = model.IdCategoria,
                NombreCategoria = model.NombreCategoria,
                LocalizacionActual = model.LocalizacionActual,
                NombreLocalizacion = model.NombreLocalizacion,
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
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static VehiculoDataModel ToDataModel(this CrearVehiculoRequest request)
        {
            return new VehiculoDataModel
            {
                PlacaVehiculo = request.PlacaVehiculo,
                ImagenVehiculo = request.ImagenVehiculo,
                CodigoInternoVehiculo = request.CodigoInternoVehiculo ?? string.Empty,
                IdMarca = request.IdMarca,
                IdCategoria = request.IdCategoria,
                LocalizacionActual = request.LocalizacionActual,
                ModeloVehiculo = request.ModeloVehiculo,
                AñoFabricacion = request.AñoFabricacion,
                ColorVehiculo = request.ColorVehiculo,
                TipoCombustible = request.TipoCombustible,
                TipoTransmision = request.TipoTransmision,
                CapacidadPasajeros = request.CapacidadPasajeros,
                CapacidadMaletas = request.CapacidadMaletas,
                NumeroPuertas = request.NumeroPuertas,
                PrecioBaseDia = request.PrecioBaseDia,
                KilometrajeActual = request.KilometrajeActual,
                CreadoPorUsuario = request.CreadoPorUsuario,
                OrigenRegistro = request.OrigenRegistro
            };
        }

        public static VehiculoDataModel ToDataModel(this ActualizarVehiculoRequest request)
        {
            return new VehiculoDataModel
            {
                IdVehiculo = request.IdVehiculo,
                PlacaVehiculo = request.PlacaVehiculo,
                ImagenVehiculo = request.ImagenVehiculo,
                IdMarca = request.IdMarca,
                IdCategoria = request.IdCategoria,
                LocalizacionActual = request.LocalizacionActual,
                ModeloVehiculo = request.ModeloVehiculo,
                AñoFabricacion = request.AñoFabricacion,
                ColorVehiculo = request.ColorVehiculo,
                TipoCombustible = request.TipoCombustible,
                TipoTransmision = request.TipoTransmision,
                CapacidadPasajeros = request.CapacidadPasajeros,
                CapacidadMaletas = request.CapacidadMaletas,
                NumeroPuertas = request.NumeroPuertas,
                PrecioBaseDia = request.PrecioBaseDia,
                KilometrajeActual = request.KilometrajeActual,
                EstadoVehiculo = VehiculoEstados.Normalizar(request.EstadoVehiculo)
            };
        }

        public static VehiculoFiltroDataModel ToDataModel(this VehiculoFiltroRequest request)
        {
            return new VehiculoFiltroDataModel
            {
                Parametro = request.Parametro,
                PlacaVehiculo = request.PlacaVehiculo,
                CodigoInternoVehiculo = request.CodigoInternoVehiculo,
                IdMarca = request.IdMarca,
                IdCategoria = request.IdCategoria,
                LocalizacionActual = request.LocalizacionActual,
                EstadoVehiculo = string.IsNullOrWhiteSpace(request.EstadoVehiculo) ? request.EstadoVehiculo : VehiculoEstados.Normalizar(request.EstadoVehiculo),
                TipoCombustible = request.TipoCombustible,
                TipoTransmision = request.TipoTransmision,
                SoloActivos = request.SoloActivos,
                InactivosAlFinal = request.InactivosAlFinal,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
