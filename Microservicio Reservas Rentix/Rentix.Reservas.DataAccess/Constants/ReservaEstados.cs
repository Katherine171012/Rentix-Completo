namespace Rentix.Reservas.DataAccess.Constants;

public static class ReservaEstados
{
    public const string Pendiente = "PEN";
    public const string Confirmada = "CON";
    public const string Cancelada = "CAN";
    public const string Expirada = "EXP";
    public const string Finalizada = "FIN";
    public const string Emitida = "EMI";

    public static bool BloqueaDisponibilidadVehiculo(string estado) =>
        estado == Pendiente || estado == Confirmada || estado == Emitida;
}
