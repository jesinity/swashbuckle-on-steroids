using Jesinity.SwashBuckleOnSteroids.Errors;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Concrete 409 error example, using the same type as runtime responses.</summary>
public sealed class ConflictExample : IExamplesProvider<ApiProblemDetails>
{
    /// <inheritdoc />
    public ApiProblemDetails GetExamples() => new()
    {
        Type = "about:blank", Title = "Conflict", Status = 409,
        Detail = "This work order is already completed. Read its current state before retrying.", Instance = "/api/work-orders",
        Code = "work_order_already_completed", TraceId = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
        Errors = []
    };
}
