using MicroservicioAutosBusiness.DTOs.Ciudad;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class CiudadBusinessMapper
    {
        public static CiudadResponse ToResponse(this CiudadDataModel model)
        {
            return new CiudadResponse
            {
                IdCiudad = model.IdCiudad,
                NombreCiudad = model.NombreCiudad,
                IdPais = model.IdPais,
                NombrePais = model.NombrePais,
                EstadoCiudad = model.EstadoCiudad,
                EsEliminado = model.EsEliminado
            };
        }

        public static CiudadDataModel ToDataModel(this CrearCiudadRequest request)
        {
            return new CiudadDataModel
            {
                NombreCiudad = request.NombreCiudad,
                IdPais = request.IdPais
            };
        }

        public static CiudadDataModel ToDataModel(this ActualizarCiudadRequest request)
        {
            return new CiudadDataModel
            {
                IdCiudad = request.IdCiudad,
                NombreCiudad = request.NombreCiudad,
                IdPais = request.IdPais
            };
        }

        public static CiudadFiltroDataModel ToDataModel(this CiudadFiltroRequest request)
        {
            return new CiudadFiltroDataModel
            {
                NombreCiudad = request.NombreCiudad,
                IdPais = request.IdPais,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
