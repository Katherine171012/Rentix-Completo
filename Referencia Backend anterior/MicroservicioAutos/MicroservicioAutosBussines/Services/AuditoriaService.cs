using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Auditoria;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class AuditoriaService : IAuditoriaService
    {
        private readonly IAuditoriaDataService _auditoriaDataService;

        public AuditoriaService(IAuditoriaDataService auditoriaDataService)
        {
            _auditoriaDataService = auditoriaDataService;
        }

        public async Task<AuditoriaResponse?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default)
        {
            var result = await _auditoriaDataService.ObtenerPorIdAsync(idAuditoria, cancellationToken);
            if (result == null) throw new NotFoundException($"Registro de auditoría {idAuditoria} no encontrado.");
            return result.ToResponse();
        }

        public async Task<IEnumerable<AuditoriaResponse>> ListarAuditoriasAsync(CancellationToken cancellationToken = default)
        {
            var results = await _auditoriaDataService.ListarAsync(cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<AuditoriaResponse>> BuscarAuditoriasAsync(AuditoriaFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var errors = AuditoriaValidator.ValidarFiltro(filtro);
            if (errors.Count > 0) throw new ValidationException("Filtros de auditoría inválidos", errors);

            var pagedResult = await _auditoriaDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);
            
            return new BusinessPagedResult<AuditoriaResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }
    }
}
