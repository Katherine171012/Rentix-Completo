using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Mappers;

public static class MarcaVehiculoDataMapper
{
    public static MarcaVehiculoDataModel ToDataModel(MarcaVehiculoEntity e) => new()
    {
        IdMarca = e.IdMarca,
        MarcaGuid = e.MarcaGuid,
        CodigoMarca = e.CodigoMarca,
        NombreMarca = e.NombreMarca,
        DescripcionMarca = e.DescripcionMarca,
        EstadoMarca = e.EstadoMarca,
        EsEliminado = e.EsEliminado,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        OrigenRegistro = e.OrigenRegistro
    };

    public static MarcaVehiculoEntity ToEntity(MarcaVehiculoDataModel m) => new()
    {
        IdMarca = m.IdMarca,
        MarcaGuid = m.MarcaGuid,
        CodigoMarca = m.CodigoMarca,
        NombreMarca = m.NombreMarca,
        DescripcionMarca = m.DescripcionMarca,
        EstadoMarca = m.EstadoMarca,
        EsEliminado = m.EsEliminado,
        CreadoPorUsuario = m.CreadoPorUsuario,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        OrigenRegistro = m.OrigenRegistro
    };
}
