using MicroservicioAutosBusiness.DTOs.UsuarioRol;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class UsuarioRolBusinessMapper
    {
        public static UsuarioRolResponse ToResponse(this UsuarioRolDataModel model)
        {
            return new UsuarioRolResponse
            {
                IdUsuarioRol = model.IdUsuarioRol,
                IdUsuario = model.IdUsuario,
                IdRol = model.IdRol,
                NombreRol = model.NombreRol,
                EstadoUsuarioRol = model.EstadoUsuarioRol,
                Activo = model.Activo,
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static UsuarioRolDataModel ToDataModel(this AsignarRolUsuarioRequest request)
        {
            return new UsuarioRolDataModel
            {
                IdUsuario = request.IdUsuario,
                IdRol = request.IdRol,
                CreadoPorUsuario = request.CreadoPorUsuario,
                EstadoUsuarioRol = UsuarioRolEstados.Activo,
                EsEliminado = false,
                Activo = true,
                FechaRegistroUtc = DateTime.UtcNow
            };
        }
    }
}
