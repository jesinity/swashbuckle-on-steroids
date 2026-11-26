using Jesinity.SwashBuckleOnSteroids.Errors;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Concrete 415 error example, using the same type as runtime responses.</summary>
public sealed class UnsupportedMediaTypeExample : IExamplesProvider<ApiProblemDetails>
{
    /// <inheritdoc />
    public ApiProblemDetails GetExamples() => new()
    {
        Type = "about:blank", Title = "Unsupported Media Type", Status = 415,
        Detail = "Send the request body as application/json.", Instance = "/api/work-orders",
        Code = "unsupported_media_type", TraceId = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
        Errors = []
    };
}
