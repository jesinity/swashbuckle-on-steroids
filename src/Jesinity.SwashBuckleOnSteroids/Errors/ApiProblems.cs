using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Jesinity.SwashBuckleOnSteroids.Errors;

/// <summary>Single factory for errors produced by controllers, model binding and middleware.</summary>
public static class ApiProblems
{
    /// <summary>Creates a safe error with standard fields and explicitly typed extension members.</summary>
    public static ApiProblemDetails Create(HttpContext context, int status, string code, string detail,
        IReadOnlyList<FieldViolation>? errors = null) => new()
    {
        Type = "about:blank",
        Title = ReasonPhrases.GetReasonPhrase(status),
        Status = status,
        Detail = detail,
        Instance = context.Request.PathBase + context.Request.Path,
        Code = code,
        TraceId = Activity.Current?.Id ?? context.TraceIdentifier,
        Errors = errors ?? []
    };

    /// <summary>Maps model-state errors without disclosing serializer exceptions or CLR type names.</summary>
    public static ApiProblemDetails Validation(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .SelectMany(entry => entry.Value!.Errors.Select(error => new FieldViolation(
                string.IsNullOrEmpty(entry.Key) ? "$" : entry.Key,
                entry.Key.StartsWith('$') || error.Exception is not null
                    ? "The JSON value is invalid or a required property is missing."
                    : string.IsNullOrWhiteSpace(error.ErrorMessage) ? "The value is invalid." : error.ErrorMessage)))
            .ToArray();
        return Create(context.HttpContext, 400, "validation_failed",
            "Correct the indicated fields and submit the request again.", errors);
    }

    /// <summary>Creates a problem for an otherwise empty framework error response.</summary>
    public static ApiProblemDetails ForStatus(HttpContext context, int status) => status switch
    {
        404 => Create(context, status, "route_not_found", "No endpoint matches this request path."),
        405 => Create(context, status, "method_not_allowed", "This endpoint does not support the requested HTTP method."),
        415 => Create(context, status, "unsupported_media_type", "Send the request body as application/json."),
        _ => Create(context, status, "request_failed", "The request could not be processed.")
    };

    /// <summary>Returns a controller result with the correct problem media type.</summary>
    public static ObjectResult Result(ApiProblemDetails problem) => new(problem)
    {
        StatusCode = problem.Status,
        ContentTypes = { "application/problem+json" }
    };

    /// <summary>Writes the same contract from middleware.</summary>
    public static Task WriteAsync(HttpContext context, ApiProblemDetails problem)
    {
        context.Response.StatusCode = problem.Status ?? 500;
        return context.Response.WriteAsJsonAsync(problem, options: null,
            contentType: "application/problem+json", cancellationToken: context.RequestAborted);
    }
}
