namespace MicroservicioAutosDataAccess.Constants
{
    /// <summary>
    /// Estados de reserva (códigos cortos VARCHAR, alineados con la columna res_estado en BD).
    /// Convención: PEN pendiente, CON confirmada, CAN cancelada, INA inactiva por baja lógica.
    /// </summary>
    public static class ReservaEstados
    {
        public const string Pendiente = "PEN";
        public const string Confirmada = "CON";
        public const string EnCurso = "CUR";
        public const string Finalizada = "FIN";
        public const string Cancelada = "CAN";
        public const string Inactiva = "INA";

        /// <summary>Código legado antes de alinear con CU (CON).</summary>
        public const string ConfirmadaLegacy = "CFM";

        /// <summary>Reservas que ocupan el vehículo en el calendario (no canceladas ni inactivas).</summary>
        public static bool BloqueaDisponibilidadVehiculo(string estado) =>
            estado == Pendiente || estado == Confirmada || estado == ConfirmadaLegacy;

        /// <summary>Estados que el panel puede enviar en PUT de reserva (no incluye INA; es interno).</summary>
        public static readonly IReadOnlyCollection<string> PermitidosEnActualizacionAdministrativa =
            new[] { Pendiente, Confirmada, ConfirmadaLegacy, Cancelada };

        public static bool EsValidoParaActualizacionAdministrativa(string? estado) =>
            !string.IsNullOrWhiteSpace(estado) &&
            PermitidosEnActualizacionAdministrativa.Contains(estado);

        public static bool EsReservaConfirmada(string? estado) =>
            estado == Confirmada || estado == ConfirmadaLegacy;
    }
}
