using MicroservicioAutosBusiness.DTOs.Cliente;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Models;
using System;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class ClienteBusinessMapper
    {
        public static ClienteResponse ToResponse(this ClienteDataModel model, IReadOnlyList<string>? advertencias = null)
        {
            return new ClienteResponse
            {
                IdCliente = model.IdCliente,
                CliGuid = model.CliGuid,
                CliNombres = model.CliNombres,
                CliApellidos = model.CliApellidos,
                CliRazonSocial = model.CliRazonSocial,
                CliTipoIdentificacion = model.CliTipoIdentificacion,
                CliNumeroIdentificacion = model.CliNumeroIdentificacion,
                CliCorreoElectronico = model.CliCorreoElectronico,
                CliTelefono = model.CliTelefono,
                CliDireccion = model.CliDireccion,
                CliEsPersonaJuridica = model.CliEsPersonaJuridica,
                CliEstado = model.CliEstado,
                CliEsEliminado = model.CliEsEliminado,
                Advertencias = advertencias ?? Array.Empty<string>(),
                CliFechaRegistroUtc = model.CliFechaRegistroUtc
            };
        }

        public static ClienteDataModel ToDataModel(this CrearClienteRequest request)
        {
            return new ClienteDataModel
            {
                CliNombres = request.CliNombres,
                CliApellidos = request.CliApellidos,
                CliRazonSocial = request.CliRazonSocial,
                CliTipoIdentificacion = request.CliTipoIdentificacion,
                CliNumeroIdentificacion = request.CliNumeroIdentificacion,
                CliCorreoElectronico = request.CliCorreoElectronico,
                CliTelefono = request.CliTelefono,
                CliDireccion = request.CliDireccion,
                CliEsPersonaJuridica = request.CliEsPersonaJuridica,
                CliCreadoPorUsuario = request.CliCreadoPorUsuario,

                // Defaults requeridos por BD / configuración EF
                CliGuid = Guid.NewGuid(),
                CliEstado = ClienteEstados.Activo,
                CliEsEliminado = false,
                CliFechaRegistroUtc = DateTime.UtcNow,
                CliAccionUltima = "CREAR"
            };
        }

        public static ClienteDataModel ToDataModel(this ActualizarClienteRequest request)
        {
            return new ClienteDataModel
            {
                IdCliente = request.IdCliente,
                CliNombres = request.CliNombres,
                CliApellidos = request.CliApellidos,
                CliRazonSocial = request.CliRazonSocial,
                CliCorreoElectronico = request.CliCorreoElectronico,
                CliTelefono = request.CliTelefono,
                CliDireccion = request.CliDireccion,
                CliEstado = request.CliEstado,
                CliModificadoPorUsuario = request.CliModificadoPorUsuario,
                CliModificadoDesde = request.CliModificadoDesde,
                CliFechaModificacionUtc = DateTime.UtcNow,
                CliAccionUltima = "ACTUALIZAR"
            };
        }

        public static ClienteFiltroDataModel ToDataModel(this ClienteFiltroRequest request)
        {
            return new ClienteFiltroDataModel
            {
                Parametro = request.Parametro,
                Nombres = request.CliNombres,
                Apellidos = request.CliApellidos,
                NumeroIdentificacion = request.CliNumeroIdentificacion,
                CorreoElectronico = request.CliCorreoElectronico,
                Estado = string.IsNullOrWhiteSpace(request.CliEstado) ? request.CliEstado : ClienteEstados.Normalizar(request.CliEstado),
                EsPersonaJuridica = request.CliEsPersonaJuridica,
                SoloActivos = request.SoloActivos,
                InactivosAlFinal = request.InactivosAlFinal,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
