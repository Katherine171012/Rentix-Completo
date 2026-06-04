using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Factura;

namespace MicroservicioAutosBusiness.Validators
{
    public static class FacturaValidator
    {
    private const int FacNumeroMaxLength = 50;

        public static IReadOnlyCollection<string> ValidarGeneracion(GenerarFacturaRequest request)
        {
            var errors = new List<string>();

            if (request.FacIdReserva <= 0)
                errors.Add("La reserva es obligatoria.");

            if (request.FacIdCliente <= 0)
                errors.Add("El cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.FacNumero))
                errors.Add("El número de factura es obligatorio.");
            else if (request.FacNumero.Trim().Length > FacNumeroMaxLength)
                errors.Add($"El número de factura no puede superar {FacNumeroMaxLength} caracteres.");

            if (request.FacSubtotal < 0)
                errors.Add("El subtotal no puede ser negativo.");

            if (request.FacImpuesto < 0)
                errors.Add("El impuesto no puede ser negativo.");

            if (request.FacTotal <= 0)
                errors.Add("El total de la factura debe ser mayor a cero.");

            return errors.AsReadOnly();
        }
    }
}
