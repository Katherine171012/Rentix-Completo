namespace MicroservicioAutosBusiness.DTOs.MarcaVehiculo
{
    public class ActualizarMarcaVehiculoRequest
    {
        public int IdMarca { get; set; }
        public string NombreMarca { get; set; } = null!;
    }
}

