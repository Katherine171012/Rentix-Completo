using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Business.Clients;

namespace Middleware.Rentix.Interno.Api.Helpers;

public static class InternoControllerHelper
{
    public static ActionResult ToActionResult(this InternoRawResult result) =>
        new ContentResult
        {
            StatusCode = result.StatusCode,
            Content = result.Body,
            ContentType = string.IsNullOrWhiteSpace(result.ContentType) ? "application/json" : result.ContentType
        };

    public static async Task<ActionResult> ToActionResultTask(this Task<InternoRawResult> task) =>
        (await task.ConfigureAwait(false)).ToActionResult();
}
