namespace MicroservicioAutosBusiness.DTOs.Rol
{
    public class CrearRolRequest
    {
        public string NombreRol { get; set; } = null!;
        public string? DescripcionRol { get; set; }
        public string CreadoPorUsuario { get; set; } = null!;
    }
}

