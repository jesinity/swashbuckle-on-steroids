using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Jesinity.SwashBuckleOnSteroids.Errors;

/// <summary>RFC 9457 problem with explicit, typed extension members shared by runtime and OpenAPI.</summary>
public sealed class ApiProblemDetails : ProblemDetails
{
    /// <summary>Stable application error code. Branch on this value, not the human-readable detail.</summary>
    [Required]
    public required string Code { get; init; }

    /// <summary>Trace identifier for correlating this failure with server logs.</summary>
    [Required]
    public required string TraceId { get; init; }

    /// <summary>Validation failures; an empty array for errors unrelated to individual fields.</summary>
    [Required]
    public IReadOnlyList<FieldViolation> Errors { get; init; } = [];
}
