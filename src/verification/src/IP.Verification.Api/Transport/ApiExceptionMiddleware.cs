namespace IP.Verification.Api.Transport;

internal sealed class ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // No response is manufactured for a disconnected caller.
            throw;
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            // Exception messages can contain paths, tokens or source data. Log only safe identifiers.
            logger.LogError("Request {RequestId} failed with {ExceptionType}",
                context.TraceIdentifier, exception.GetType().Name);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.Headers.CacheControl = "no-store";
            await context.Response.WriteAsJsonAsync(ApiErrors.Internal(context.TraceIdentifier), context.RequestAborted);
        }
    }
}
