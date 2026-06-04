using System.Collections.Generic;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class ConfirmarReservaOutcome
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdFactura { get; set; }
        public string? NumeroFactura { get; set; }
        public IReadOnlyList<string> Errores { get; set; } = new List<string>();

        public static ConfirmarReservaOutcome Ok(int idFactura, string numeroFactura, string mensaje) => new()
        {
            Exito = true,
            Mensaje = mensaje,
            IdFactura = idFactura,
            NumeroFactura = numeroFactura
        };

        public static ConfirmarReservaOutcome Fail(string mensaje, IReadOnlyList<string>? errores = null) => new()
        {
            Exito = false,
            Mensaje = mensaje,
            Errores = errores ?? new List<string>()
        };
    }
}
