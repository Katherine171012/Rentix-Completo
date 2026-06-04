namespace MicroservicioAutosDataManagement.Models
{
    /// <summary>
    /// Modelo interno usado para verificar credenciales. Contiene hash y salt para validación segura.
    /// </summary>
    public class LoginDataModel
    {
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string PasswordSalt { get; set; } = null!;
        public string EstadoUsuario { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
