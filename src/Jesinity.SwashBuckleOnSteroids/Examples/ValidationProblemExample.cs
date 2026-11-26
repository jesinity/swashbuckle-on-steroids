using Jesinity.SwashBuckleOnSteroids.Errors;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Concrete 400 error example, using the same type as runtime responses.</summary>
public sealed class ValidationProblemExample : IExamplesProvider<ApiProblemDetails>
{
    /// <inheritdoc />
    public ApiProblemDetails GetExamples() => new()
    {
        Type = "about:blank", Title = "Bad Request", Status = 400,
        Detail = "Correct the indicated fields and submit the request again.", Instance = "/api/work-orders",
        Code = "validation_failed", TraceId = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
        Errors = [new FieldViolation("VehicleId", "The field VehicleId must match the regular expression '^[A-Z]{3}-[0-9]{3}$'.")]
    };
}
