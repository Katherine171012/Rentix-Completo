using MicroservicioAutosBusiness.DTOs.MarcaVehiculo;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class MarcaVehiculoBusinessMapper
    {
        public static MarcaVehiculoResponse ToResponse(this MarcaVehiculoDataModel model)
        {
            return new MarcaVehiculoResponse
            {
                IdMarca = model.IdMarca,
                NombreMarca = model.NombreMarca,
                EstadoMarca = model.EstadoMarca,
                EsEliminado = model.EsEliminado
            };
        }

        public static MarcaVehiculoDataModel ToDataModel(this CrearMarcaVehiculoRequest request)
        {
            return new MarcaVehiculoDataModel
            {
                NombreMarca = request.NombreMarca
            };
        }

        public static MarcaVehiculoDataModel ToDataModel(this ActualizarMarcaVehiculoRequest request)
        {
            return new MarcaVehiculoDataModel
            {
                IdMarca = request.IdMarca,
                NombreMarca = request.NombreMarca
            };
        }
    }
}
