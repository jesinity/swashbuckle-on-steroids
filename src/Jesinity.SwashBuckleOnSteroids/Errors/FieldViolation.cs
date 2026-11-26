namespace Jesinity.SwashBuckleOnSteroids.Errors;

/// <summary>A concrete validation failure, without arbitrary dictionary properties.</summary>
/// <param name="Field">Model field or JSON path; "$" means the complete request body.</param>
/// <param name="Message">A safe, actionable explanation.</param>
public sealed record FieldViolation(string Field, string Message);
