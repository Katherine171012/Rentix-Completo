namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>
    /// Estados de factura alineados con fac_estado en BD y casos de uso (ACT/CAN/INA).
    /// </summary>
    public static class FacturaEstados
    {
        public const string Activa = "ACT";

        public const string Cancelada = "CAN";

        public const string Inactiva = "INA";

        /// <summary>Compatibilidad con datos o clientes que aún envíen el código anterior.</summary>
        public const string AnuladaLegacy = "ANU";

        public static bool EsFacturaOperativa(string? estado) =>
            string.Equals(estado, Activa, StringComparison.OrdinalIgnoreCase);
    }
}
