using Jesinity.SwashBuckleOnSteroids.Errors;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Concrete 500 error example, using the same type as runtime responses.</summary>
public sealed class InternalErrorExample : IExamplesProvider<ApiProblemDetails>
{
    /// <inheritdoc />
    public ApiProblemDetails GetExamples() => new()
    {
        Type = "about:blank", Title = "Internal Server Error", Status = 500,
        Detail = "An unexpected error occurred. Contact support with the traceId.", Instance = "/api/work-orders",
        Code = "internal_error", TraceId = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
        Errors = []
    };
}
