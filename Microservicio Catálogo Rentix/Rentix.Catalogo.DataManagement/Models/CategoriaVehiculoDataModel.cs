namespace Rentix.Catalogo.DataManagement.Models;

public class CategoriaVehiculoDataModel
{
    public int IdCategoria { get; set; }
    public Guid CategoriaGuid { get; set; }
    public string CodigoCategoria { get; set; } = null!;
    public string NombreCategoria { get; set; } = null!;
    public string? DescripcionCategoria { get; set; }
    public string EstadoCategoria { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public string OrigenRegistro { get; set; } = null!;
}
