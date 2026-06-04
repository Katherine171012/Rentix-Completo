using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Mappers;

public static class CategoriaVehiculoDataMapper
{
    public static CategoriaVehiculoDataModel ToDataModel(CategoriaVehiculoEntity e) => new()
    {
        IdCategoria = e.IdCategoria,
        CategoriaGuid = e.CategoriaGuid,
        CodigoCategoria = e.CodigoCategoria,
        NombreCategoria = e.NombreCategoria,
        DescripcionCategoria = e.DescripcionCategoria,
        EstadoCategoria = e.EstadoCategoria,
        EsEliminado = e.EsEliminado,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        OrigenRegistro = e.OrigenRegistro
    };

    public static CategoriaVehiculoEntity ToEntity(CategoriaVehiculoDataModel m) => new()
    {
        IdCategoria = m.IdCategoria,
        CategoriaGuid = m.CategoriaGuid,
        CodigoCategoria = m.CodigoCategoria,
        NombreCategoria = m.NombreCategoria,
        DescripcionCategoria = m.DescripcionCategoria,
        EstadoCategoria = m.EstadoCategoria,
        EsEliminado = m.EsEliminado,
        CreadoPorUsuario = m.CreadoPorUsuario,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        OrigenRegistro = m.OrigenRegistro
    };
}
