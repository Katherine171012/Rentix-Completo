namespace MicroservicioAutosBusiness.DTOs.Auth
{
    /// <summary>Registro de cuenta ecommerce (cliente + usuario + rol CLIENTE) en una sola operación.</summary>
    public class RegisterClienteRequest
    {
        public string Username { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Password { get; set; } = null!;

        public string CliTipoIdentificacion { get; set; } = null!;
        public string CliNumeroIdentificacion { get; set; } = null!;

        /// <summary>Obligatorio si el cliente no existe aún en <c>cliente</c>.</summary>
        public string? CliNombres { get; set; }
        public string? CliApellidos { get; set; }
        public string? CliRazonSocial { get; set; }
        public string? CliCorreoElectronico { get; set; }
        public string? CliTelefono { get; set; }
        public string? CliDireccion { get; set; }
        public bool CliEsPersonaJuridica { get; set; }
    }
}
