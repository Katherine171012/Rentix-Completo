using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Infrastructure;
using Middleware.Rentix.Interno.Api.Models.Common;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.DTOs.Seguridad.Auditoria;
using Middleware.Rentix.Interno.Business.Models.Common;

namespace Middleware.Rentix.Interno.Api.Controllers.Seguridad;

[ApiController]
[AllowAnonymous]
[Tags("Auditoría")]
[Route("api/v1/interno/auditorias")]
public sealed class AuditoriaController : InternoControllerBase
{
    protected override string HttpClientName => RentixHttpClientNames.Seguridad;
    public AuditoriaController(IInternoRequestProxy proxy) : base(proxy) { }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AuditoriaResponse>>), StatusCodes.Status200OK)]
    public Task<ActionResult> Listar(CancellationToken cancellationToken = default) =>
        ProxyGet(RentixInternoApiPaths.Seguridad.Auditorias, cancellationToken);

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<AuditoriaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public Task<ActionResult> ObtenerPorId([FromRoute] long id, CancellationToken cancellationToken = default) =>
        ProxyGet($"{RentixInternoApiPaths.Seguridad.Auditorias}/{id}", cancellationToken);

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(ApiResponse<BusinessPagedResult<AuditoriaResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<ActionResult> Buscar([FromBody] AuditoriaFiltroRequest request, CancellationToken cancellationToken = default) =>
        ProxyPost($"{RentixInternoApiPaths.Seguridad.Auditorias}/buscar", cancellationToken);
}
