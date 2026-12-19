using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace JobTrack.Api.ExceptionHandling;

// Domain kuralı ihlal edilince (ArgumentException) 500 yerine 400 Bad Request döner.
public class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ArgumentException)
        {
            return false; // Bu hatayı ben ele almıyorum, sıradaki işleyiciye geçsin.
        }

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

        // ProblemDetails: HTTP API'lerde hata cevabı için standart biçim.
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Geçersiz istek",
            Detail = exception.Message
        }, cancellationToken);

        return true;
    }
}
