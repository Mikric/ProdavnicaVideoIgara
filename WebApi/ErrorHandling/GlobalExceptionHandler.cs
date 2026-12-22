using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace WebApi.ErrorHandling
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is ReferencaNePostojiException refEx)
            {
                await Results.Problem(
                    title: "Nevalidna referenca",
                    detail: refEx.Message,
                    statusCode: StatusCodes.Status400BadRequest
                ).ExecuteAsync(httpContext);
                return true;
            }

            if(exception is FluentValidation.ValidationException valEx)
            {
                var errors = valEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                await Results.ValidationProblem(errors).ExecuteAsync(httpContext);
                return true;
            }

            if(exception is VideoIgraVecPostojiException dupEx)
            {
                await Results.Problem(
                    title: "Video igra vec postoji",
                    detail: dupEx.Message,
                    statusCode: StatusCodes.Status400BadRequest
                    ).ExecuteAsync(httpContext);
                return true;
            }

            if (exception is AuthException authEx)
            {
                await Results.Problem(
                    title: "Greska pri autentikaciji",
                    detail: authEx.Message,
                    statusCode: StatusCodes.Status401Unauthorized
                ).ExecuteAsync(httpContext);
                return true;
            }

            if (exception is ZanrVecPostojiException zanrEx)
            {
                await Results.Problem(
                    title: "Zanr vec postoji",
                    detail: zanrEx.Message,
                    statusCode: StatusCodes.Status400BadRequest
                ).ExecuteAsync(httpContext);
                return true;
            }

            return false;
        }
    }
}
