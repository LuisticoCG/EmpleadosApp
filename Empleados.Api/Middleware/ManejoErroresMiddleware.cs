using Microsoft.AspNetCore.Mvc;

namespace Empleados.Api.Middleware;

public class ManejoErroresMiddleware(RequestDelegate next, ILogger<ManejoErroresMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado en {Metodo} {Ruta}",
                context.Request.Method, context.Request.Path);

            var problema = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Ocurrió un error interno",
                Detail = "Intenta de nuevo más tarde. Si el problema continúa, contacta al administrador."
            };

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(problema);
        }
    }
}