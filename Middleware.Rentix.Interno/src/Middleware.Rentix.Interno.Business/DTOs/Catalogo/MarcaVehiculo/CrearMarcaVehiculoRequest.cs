namespace Middleware.Rentix.Interno.Business.DTOs.Catalogo.MarcaVehiculo;

public class CrearMarcaVehiculoRequest
{
    public string CodigoMarca { get; set; } = null!;
    public string NombreMarca { get; set; } = null!;
    public string? DescripcionMarca { get; set; }
    public string? CreadoPorUsuario { get; set; }
    public string? OrigenRegistro { get; set; }
}
