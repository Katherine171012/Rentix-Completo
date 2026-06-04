using Rentix.Seguridad.Business.DTOs.UsuarioRol;
using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.Business.Mappers;

public static class UsuarioRolBusinessMapper
{
    public static UsuarioRolResponse ToResponse(this UsuarioRolDataModel model) => new()
    {
        IdUsuarioRol = model.IdUsuarioRol,
        IdUsuario = model.IdUsuario,
        IdRol = model.IdRol,
        NombreRol = model.NombreRol,
        EstadoUsuarioRol = model.EstadoUsuarioRol,
        Activo = model.Activo,
        FechaRegistroUtc = model.FechaRegistroUtc
    };

    public static UsuarioRolDataModel ToDataModel(this AsignarRolUsuarioRequest request) => new()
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
