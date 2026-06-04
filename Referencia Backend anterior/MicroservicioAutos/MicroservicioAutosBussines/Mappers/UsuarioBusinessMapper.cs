using MicroservicioAutosBusiness.DTOs.Usuario;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class UsuarioBusinessMapper
    {
        public static UsuarioResponse ToResponse(this UsuarioDataModel model)
        {
            return new UsuarioResponse
            {
                IdUsuario = model.IdUsuario,
                UsuarioGuid = model.UsuarioGuid,
                Username = model.Username,
                Correo = model.Correo,
                EstadoUsuario = model.EstadoUsuario,
                Activo = model.Activo,
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static UsuarioDataModel ToDataModel(this CrearUsuarioRequest request)
        {
            return new UsuarioDataModel
            {
                Username = request.Username,
                Correo = request.Correo,
                // Password se maneja en el servicio para Hash/Salt
                CreadoPorUsuario = request.CreadoPorUsuario
            };
        }

        public static UsuarioDataModel ToDataModel(this ActualizarUsuarioRequest request)
        {
            return new UsuarioDataModel
            {
                IdUsuario = request.IdUsuario,
                Correo = request.Correo,
                EstadoUsuario = request.EstadoUsuario,
                Activo = request.Activo,
                ModificadoPorUsuario = request.ModificadoPorUsuario
            };
        }
    }
}
