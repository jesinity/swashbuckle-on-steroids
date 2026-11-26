using Microsoft.AspNetCore.Diagnostics;

namespace Jesinity.SwashBuckleOnSteroids.Errors;

/// <summary>Logs unexpected exceptions and returns a safe, consistent public problem.</summary>
public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var problem = ApiProblems.Create(context, 500, "internal_error",
            "An unexpected error occurred. Contact support with the traceId.");
        logger.LogError(exception, "Unhandled request failure. TraceId: {TraceId}", problem.TraceId);
        await ApiProblems.WriteAsync(context, problem);
        return true;
    }
}
