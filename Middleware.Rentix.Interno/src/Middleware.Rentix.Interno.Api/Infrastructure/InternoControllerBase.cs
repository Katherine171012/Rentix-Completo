using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Api.Helpers;
using Middleware.Rentix.Interno.Business.Clients;

namespace Middleware.Rentix.Interno.Api.Infrastructure;

/// <summary>Base para controladores BFF: reenvío transparente al microservicio.</summary>
public abstract class InternoControllerBase : ControllerBase
{
    private readonly IInternoRequestProxy _proxy;

    protected InternoControllerBase(IInternoRequestProxy proxy) => _proxy = proxy;

    protected abstract string HttpClientName { get; }

    protected Task<ActionResult> ProxyGet(string relativePath, CancellationToken cancellationToken = default) =>
        _proxy.ForwardAsync(HttpClientName, HttpMethod.Get, relativePath, cancellationToken).ToActionResultTask();

    protected Task<ActionResult> ProxyPost(string relativePath, CancellationToken cancellationToken = default) =>
        _proxy.ForwardAsync(HttpClientName, HttpMethod.Post, relativePath, cancellationToken).ToActionResultTask();

    protected Task<ActionResult> ProxyPut(string relativePath, CancellationToken cancellationToken = default) =>
        _proxy.ForwardAsync(HttpClientName, HttpMethod.Put, relativePath, cancellationToken).ToActionResultTask();
}
