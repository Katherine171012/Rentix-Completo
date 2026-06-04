using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Interno.Business.Clients;

namespace Middleware.Rentix.Interno.Api.Helpers;

public static class ReservasInternoControllerHelper
{
    public static ActionResult ToActionResult(this ReservasInternoCallResult result)
    {
        if (result.Body is string json)
        {
            return new ContentResult
            {
                StatusCode = result.StatusCode,
                Content = json,
                ContentType = "application/json"
            };
        }

        return new ObjectResult(result.Body) { StatusCode = result.StatusCode };
    }

    public static async Task<ActionResult> ToActionResultTask(this Task<ReservasInternoCallResult> task) =>
        (await task.ConfigureAwait(false)).ToActionResult();
}
