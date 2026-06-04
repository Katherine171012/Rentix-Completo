using Rentix.Localizaciones.Business.DTOs.Pais;
using Rentix.Localizaciones.DataManagement.Models;

namespace Rentix.Localizaciones.Business.Mappers;

public static class PaisBusinessMapper
{
    public static PaisResponse ToResponse(this PaisDataModel model) => new()
    {
        IdPais = model.IdPais,
        NombrePais = model.NombrePais,
        EstadoPais = model.EstadoPais,
        EsEliminado = model.EsEliminado
    };

    public static PaisDataModel ToDataModel(this CrearPaisRequest request) => new()
    {
        NombrePais = request.NombrePais
    };

    public static PaisDataModel ToDataModel(this ActualizarPaisRequest request) => new()
    {
        IdPais = request.IdPais,
        NombrePais = request.NombrePais
    };
}
