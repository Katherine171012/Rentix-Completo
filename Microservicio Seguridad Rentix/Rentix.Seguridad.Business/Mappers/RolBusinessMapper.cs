using Rentix.Seguridad.Business.DTOs.Rol;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.Business.Mappers;

public static class RolBusinessMapper
{
    public static RolResponse ToResponse(this RolDataModel model) => new()
    {
        IdRol = model.IdRol,
        RolGuid = model.RolGuid,
        NombreRol = model.NombreRol,
        DescripcionRol = model.DescripcionRol,
        EstadoRol = model.EstadoRol,
        Activo = model.Activo,
        FechaRegistroUtc = model.FechaRegistroUtc
    };

    public static RolDataModel ToDataModel(this CrearRolRequest request) => new()
    {
        NombreRol = request.NombreRol,
        DescripcionRol = request.DescripcionRol,
        CreadoPorUsuario = request.CreadoPorUsuario
    };

    public static RolDataModel ToDataModel(this ActualizarRolRequest request) => new()
    {
        IdRol = request.IdRol,
        NombreRol = request.NombreRol,
        DescripcionRol = request.DescripcionRol,
        EstadoRol = request.EstadoRol,
        Activo = request.Activo,
        ModificadoPorUsuario = request.ModificadoPorUsuario
    };
}
