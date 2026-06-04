namespace Rentix.Catalogo.DataManagement.Models;

public class MarcaVehiculoDataModel
{
    public int IdMarca { get; set; }
    public Guid MarcaGuid { get; set; }
    public string CodigoMarca { get; set; } = null!;
    public string NombreMarca { get; set; } = null!;
    public string? DescripcionMarca { get; set; }
    public string EstadoMarca { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public string OrigenRegistro { get; set; } = null!;
}
