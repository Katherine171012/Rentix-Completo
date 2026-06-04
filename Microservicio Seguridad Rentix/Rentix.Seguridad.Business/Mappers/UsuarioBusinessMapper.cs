using Rentix.Seguridad.Business.DTOs.Usuario;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.Business.Mappers;

public static class UsuarioBusinessMapper
{
    public static UsuarioResponse ToResponse(this UsuarioDataModel model) => new()
    {
        IdUsuario = model.IdUsuario,
        IdCliente = model.IdCliente,
        UsuarioGuid = model.UsuarioGuid,
        Username = model.Username,
        Correo = model.Correo,
        EstadoUsuario = model.EstadoUsuario,
        Activo = model.Activo,
        FechaRegistroUtc = model.FechaRegistroUtc
    };

    public static UsuarioDataModel ToDataModel(this CrearUsuarioRequest request) => new()
    {
        IdCliente = request.IdCliente,
        Username = request.Username,
        Correo = request.Correo,
        CreadoPorUsuario = request.CreadoPorUsuario
    };

    public static UsuarioDataModel ToDataModel(this ActualizarUsuarioRequest request) => new()
    {
        IdUsuario = request.IdUsuario,
        Correo = request.Correo,
        EstadoUsuario = request.EstadoUsuario,
        Activo = request.Activo,
        ModificadoPorUsuario = request.ModificadoPorUsuario
    };
}
