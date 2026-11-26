using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace Jesinity.SwashBuckleOnSteroids.Contracts;

/// <summary>Schedule one maintenance task for one vehicle.</summary>
public sealed record CreateWorkOrderRequest
{
    /// <summary>Synthetic fleet asset reference, for example VAN-042.</summary>
    [Required, RegularExpression("^[A-Z]{3}-[0-9]{3}$")]
    [SwaggerSchema(Description = "Fleet reference: three uppercase letters, a hyphen and three digits. Example: `VAN-042`.")]
    public required string VehicleId { get; init; }

    /// <summary>Human-readable maintenance instructions, between 5 and 200 characters.</summary>
    [Required, StringLength(200, MinimumLength = 5)]
    public required string Description { get; init; }

    /// <summary>Scheduling priority; omitted values default to Routine.</summary>
    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; init; } = Priority.Routine;

    /// <summary>Odometer reading in kilometres, from zero to two million inclusive.</summary>
    [Required, Range(0, 2_000_000)]
    public required int? OdometerKm { get; init; }
}
