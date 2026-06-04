namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>Tipos de identificación admitidos (CU-ADM-13 natural / jurídica).</summary>
    public static class ClienteTiposIdentificacion
    {
        public const string Cedula = "CED";

        public const string CedulaAlt = "CI";

        public const string Ruc = "RUC";

        public static bool EsTipoPersonaNatural(string? tipo) =>
            string.Equals(tipo, Cedula, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(tipo, CedulaAlt, StringComparison.OrdinalIgnoreCase);

        public static bool EsTipoPersonaJuridica(string? tipo) =>
            string.Equals(tipo, Ruc, StringComparison.OrdinalIgnoreCase);
    }
}
