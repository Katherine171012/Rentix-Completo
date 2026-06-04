namespace MicroservicioAutosBusiness.DTOs.Usuario
{
    public class CambiarClaveUsuarioRequest
    {
        public string ClaveActual { get; set; } = null!;
        public string NuevaClave { get; set; } = null!;
        public string? ModificadoPorUsuario { get; set; }
    }
}
