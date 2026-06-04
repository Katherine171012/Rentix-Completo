namespace MicroservicioAutosBusiness.DTOs.CategoriaVehiculo
{
    public class ActualizarCategoriaVehiculoRequest
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; } = null!;
        public string? DescripcionCategoria { get; set; }
    }
}

