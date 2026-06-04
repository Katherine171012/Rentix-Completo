using MicroservicioAutosBusiness.DTOs.CategoriaVehiculo;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class CategoriaVehiculoBusinessMapper
    {
        public static CategoriaVehiculoResponse ToResponse(this CategoriaVehiculoDataModel model)
        {
            return new CategoriaVehiculoResponse
            {
                IdCategoria = model.IdCategoria,
                NombreCategoria = model.NombreCategoria,
                DescripcionCategoria = model.DescripcionCategoria,
                EstadoCategoria = model.EstadoCategoria,
                EsEliminado = model.EsEliminado
            };
        }

        public static CategoriaVehiculoDataModel ToDataModel(this CrearCategoriaVehiculoRequest request)
        {
            return new CategoriaVehiculoDataModel
            {
                NombreCategoria = request.NombreCategoria,
                DescripcionCategoria = request.DescripcionCategoria
            };
        }

        public static CategoriaVehiculoDataModel ToDataModel(this ActualizarCategoriaVehiculoRequest request)
        {
            return new CategoriaVehiculoDataModel
            {
                IdCategoria = request.IdCategoria,
                NombreCategoria = request.NombreCategoria,
                DescripcionCategoria = request.DescripcionCategoria
            };
        }
    }
}
