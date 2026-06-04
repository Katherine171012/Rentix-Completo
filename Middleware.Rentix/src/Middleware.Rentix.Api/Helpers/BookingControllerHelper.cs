using Microsoft.AspNetCore.Mvc;
using Middleware.Rentix.Business.Booking.Common;

namespace Middleware.Rentix.Api.Helpers;

/// <summary>Envelope estándar del contrato Booking: status, mensaje, data.</summary>
public static class BookingControllerHelper
{
    public static ActionResult ToActionResult<T>(this ControllerBase controller, DownstreamResult<T> result) =>
        result.IsSuccess
            ? controller.StatusCode(result.StatusCode, new BookingApiEnvelope<T>
            {
                Status = result.StatusCode,
                Mensaje = result.Mensaje,
                Data = result.Data
            })
            : controller.StatusCode(result.StatusCode, new BookingApiErrorResponse
            {
                Status = result.StatusCode,
                Mensaje = result.Mensaje,
                Errors = result.Errors
            });

    public static ActionResult ToCreatedActionResult<T>(this ControllerBase controller, DownstreamResult<T> result) =>
        controller.ToActionResult(result);
}
