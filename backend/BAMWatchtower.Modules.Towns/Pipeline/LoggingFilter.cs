using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BAMWatchtower.Modules.Towns.Pipeline;

public class LoggingFilter : IEndpointFilter
{
    private readonly ILogger<LoggingFilter> _logger;

    public LoggingFilter(ILogger<LoggingFilter> logger)
    {
        _logger = logger;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var method = context.HttpContext.Request.Method;
        var path = context.HttpContext.Request.Path;
        _logger.LogInformation("{Method} {Path} called", method, path);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var result = await next(context);
        sw.Stop();

        _logger.LogInformation("{Method} {Path} completed in {ElapsedMs}ms", method, path, sw.ElapsedMilliseconds);
        return result;
    }
}
