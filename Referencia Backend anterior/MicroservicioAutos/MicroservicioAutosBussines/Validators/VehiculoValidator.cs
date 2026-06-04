using System;
using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Vehiculo;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosBusiness.Validators
{
    public static class VehiculoValidator
    {
        private const int MaxImageUrlLength = 255;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearVehiculoRequest request)
        {
            var errors = new List<string>();
            var añoActual = (short)DateTime.UtcNow.Year;

            if (string.IsNullOrWhiteSpace(request.PlacaVehiculo))
                errors.Add("La placa del vehículo es obligatoria.");

            if (!string.IsNullOrWhiteSpace(request.CodigoInternoVehiculo) && request.CodigoInternoVehiculo.Trim().Length > 20)
                errors.Add("El código interno no puede superar 20 caracteres.");

            if (request.IdMarca <= 0)
                errors.Add("La marca es obligatoria.");

            if (request.IdCategoria <= 0)
                errors.Add("La categoría es obligatoria.");

            if (request.LocalizacionActual <= 0)
                errors.Add("La localización actual es obligatoria.");

            if (string.IsNullOrWhiteSpace(request.ModeloVehiculo))
                errors.Add("El modelo es obligatorio.");

            if (request.AñoFabricacion < 1900 || request.AñoFabricacion > añoActual)
                errors.Add($"El año de fabricación debe estar entre 1900 y {añoActual}.");

            if (request.PrecioBaseDia <= 0)
                errors.Add("El precio base por día debe ser mayor a cero.");

            if (request.CapacidadPasajeros <= 0)
                errors.Add("La capacidad de pasajeros debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(request.TipoCombustible))
                errors.Add("El tipo de combustible es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.TipoTransmision))
                errors.Add("El tipo de transmisión es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            ValidarImagenVehiculo(request.ImagenVehiculo, errors);

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarVehiculoRequest request)
        {
            var errors = new List<string>();
            var añoActual = (short)DateTime.UtcNow.Year;

            if (request.IdVehiculo <= 0)
                errors.Add("El ID del vehículo no es válido.");

            if (string.IsNullOrWhiteSpace(request.PlacaVehiculo))
                errors.Add("La placa es obligatoria (debe coincidir con la registrada; no se modifica).");

            if (request.IdMarca <= 0)
                errors.Add("La marca es obligatoria.");

            if (request.IdCategoria <= 0)
                errors.Add("La categoría es obligatoria.");

            if (request.LocalizacionActual <= 0)
                errors.Add("La localización actual es obligatoria.");

            if (string.IsNullOrWhiteSpace(request.ModeloVehiculo))
                errors.Add("El modelo es obligatorio.");

            if (request.AñoFabricacion < 1900 || request.AñoFabricacion > añoActual)
                errors.Add($"El año de fabricación debe estar entre 1900 y {añoActual}.");

            if (request.PrecioBaseDia <= 0)
                errors.Add("El precio base por día debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(request.EstadoVehiculo))
                errors.Add("El estado del vehículo es obligatorio.");
            else
            {
                var estado = VehiculoEstados.Normalizar(request.EstadoVehiculo);
                if (!VehiculoEstados.EsEstadoValido(estado))
                    errors.Add($"El estado del vehículo debe ser {VehiculoEstados.Activo} o {VehiculoEstados.Inactivo}.");
            }

            if (request.KilometrajeActual < 0)
                errors.Add("El kilometraje no puede ser negativo.");

            ValidarImagenVehiculo(request.ImagenVehiculo, errors);

            return errors.AsReadOnly();
        }

        private static void ValidarImagenVehiculo(string? imagenVehiculo, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(imagenVehiculo))
                return;

            var valor = imagenVehiculo.Trim();

            if (valor.Length > MaxImageUrlLength)
                errors.Add($"La imagen del vehículo no puede superar {MaxImageUrlLength} caracteres.");

            if (!Uri.TryCreate(valor, UriKind.Absolute, out var uri) ||
                !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add("La imagen del vehículo debe ser una URL válida que empiece con https://.");
            }
        }
    }
}
