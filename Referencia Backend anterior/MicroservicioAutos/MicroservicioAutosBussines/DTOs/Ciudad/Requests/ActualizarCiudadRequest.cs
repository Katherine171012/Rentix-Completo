namespace MicroservicioAutosBusiness.DTOs.Ciudad
{
    public class ActualizarCiudadRequest
    {
        public int IdCiudad { get; set; }
        public string NombreCiudad { get; set; } = null!;
        public int IdPais { get; set; }
    }
}

