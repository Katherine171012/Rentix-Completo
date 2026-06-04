using MicroservicioAutosBusiness.DTOs.Rol;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class RolBusinessMapper
    {
        public static RolResponse ToResponse(this RolDataModel model)
        {
            return new RolResponse
            {
                IdRol = model.IdRol,
                RolGuid = model.RolGuid,
                NombreRol = model.NombreRol,
                DescripcionRol = model.DescripcionRol,
                EstadoRol = model.EstadoRol,
                Activo = model.Activo,
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static RolDataModel ToDataModel(this CrearRolRequest request)
        {
            return new RolDataModel
            {
                NombreRol = request.NombreRol,
                DescripcionRol = request.DescripcionRol,
                CreadoPorUsuario = request.CreadoPorUsuario
            };
        }

        public static RolDataModel ToDataModel(this ActualizarRolRequest request)
        {
            return new RolDataModel
            {
                IdRol = request.IdRol,
                NombreRol = request.NombreRol,
                DescripcionRol = request.DescripcionRol,
                EstadoRol = request.EstadoRol,
                Activo = request.Activo,
                ModificadoPorUsuario = request.ModificadoPorUsuario
            };
        }
    }
}
