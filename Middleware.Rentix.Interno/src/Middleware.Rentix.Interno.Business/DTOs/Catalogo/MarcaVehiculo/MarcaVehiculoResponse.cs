namespace Middleware.Rentix.Interno.Business.DTOs.Catalogo.MarcaVehiculo;

public class MarcaVehiculoResponse
{
    public int IdMarca { get; set; }
    public string CodigoMarca { get; set; } = null!;
    public string NombreMarca { get; set; } = null!;
    public string? DescripcionMarca { get; set; }
    public string EstadoMarca { get; set; } = null!;
    public bool EsEliminado { get; set; }
}
