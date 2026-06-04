using MicroservicioAutosBusiness.DTOs.Pais;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class PaisBusinessMapper
    {
        public static PaisResponse ToResponse(this PaisDataModel model)
        {
            return new PaisResponse
            {
                IdPais = model.IdPais,
                NombrePais = model.NombrePais,
                EstadoPais = model.EstadoPais,
                EsEliminado = model.EsEliminado
            };
        }

        public static PaisDataModel ToDataModel(this CrearPaisRequest request)
        {
            return new PaisDataModel
            {
                NombrePais = request.NombrePais
            };
        }

        public static PaisDataModel ToDataModel(this ActualizarPaisRequest request)
        {
            return new PaisDataModel
            {
                IdPais = request.IdPais,
                NombrePais = request.NombrePais
            };
        }
    }
}
