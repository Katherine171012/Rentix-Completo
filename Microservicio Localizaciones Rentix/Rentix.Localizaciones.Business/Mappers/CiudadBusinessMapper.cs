using Rentix.Localizaciones.Business.DTOs.Ciudad;
using Rentix.Localizaciones.DataManagement.Models;

namespace Rentix.Localizaciones.Business.Mappers;

public static class CiudadBusinessMapper
{
    public static CiudadResponse ToResponse(this CiudadDataModel model) => new()
    {
        IdCiudad = model.IdCiudad,
        NombreCiudad = model.NombreCiudad,
        IdPais = model.IdPais,
        NombrePais = model.NombrePais,
        EstadoCiudad = model.EstadoCiudad,
        EsEliminado = model.EsEliminado
    };

    public static CiudadDataModel ToDataModel(this CrearCiudadRequest request) => new()
    {
        NombreCiudad = request.NombreCiudad,
        IdPais = request.IdPais
    };

    public static CiudadDataModel ToDataModel(this ActualizarCiudadRequest request) => new()
    {
        IdCiudad = request.IdCiudad,
        NombreCiudad = request.NombreCiudad,
        IdPais = request.IdPais
    };

    public static CiudadFiltroDataModel ToDataModel(this CiudadFiltroRequest request) => new()
    {
        NombreCiudad = request.NombreCiudad,
        IdPais = request.IdPais,
        PageNumber = request.PageNumber,
        PageSize = request.PageSize
    };
}
