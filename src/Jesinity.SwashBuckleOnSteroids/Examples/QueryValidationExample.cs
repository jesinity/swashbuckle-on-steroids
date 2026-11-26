using Jesinity.SwashBuckleOnSteroids.Errors;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Typed binding-error example for the status parameter.</summary>
public sealed class QueryValidationExample : IExamplesProvider<ApiProblemDetails>
{
    /// <inheritdoc />
    public ApiProblemDetails GetExamples() => new()
    {
        Type = "about:blank", Title = "Bad Request", Status = 400,
        Detail = "Correct the indicated fields and submit the request again.",
        Instance = "/api/work-orders", Code = "validation_failed",
        TraceId = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
        Errors = [new FieldViolation("status", "The value 'Imaginary' is not valid.")]
    };
}
