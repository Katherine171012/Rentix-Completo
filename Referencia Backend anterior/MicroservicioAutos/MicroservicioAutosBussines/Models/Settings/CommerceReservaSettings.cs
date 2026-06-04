namespace MicroservicioAutosBusiness.Models.Settings
{
    public class CommerceReservaSettings
    {
        /// <summary>Minutos desde el registro para que una reserva PEN pueda confirmarse sin considerarse expirada.</summary>
        public int MinutosExpiracionPendiente { get; set; } = 0;

        /// <summary>Porcentaje de impuesto aplicado al emitir factura en la confirmación.</summary>
        public decimal ImpuestoPorcentaje { get; set; } = 15m;
    }
}
