using Jesinity.SwashBuckleOnSteroids.Errors;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Concrete 404 error example, using the same type as runtime responses.</summary>
public sealed class NotFoundExample : IExamplesProvider<ApiProblemDetails>
{
    /// <inheritdoc />
    public ApiProblemDetails GetExamples() => new()
    {
        Type = "about:blank", Title = "Not Found", Status = 404,
        Detail = "The requested work order does not exist.", Instance = "/api/work-orders",
        Code = "work_order_not_found", TraceId = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
        Errors = []
    };
}
