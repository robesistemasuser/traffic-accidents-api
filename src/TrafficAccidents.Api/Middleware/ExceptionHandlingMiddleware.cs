namespace TrafficAccidents.Api.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
  private readonly ILogger<ExceptionHandlingMiddleware> _logger;

  public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
  {
    _logger = logger;
  }

  public async Task InvokeAsync(HttpContext context, RequestDelegate next)
  {
    try
    {
      await next(context);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Unhandled exception");

      context.Response.StatusCode = StatusCodes.Status500InternalServerError;
      context.Response.ContentType = "application/problem+json";

      await context.Response.WriteAsJsonAsync(new
      {
        title = "Unexpected error",
        status = 500,
        detail = "An unexpected error occurred"
      });
    }
  }
}
