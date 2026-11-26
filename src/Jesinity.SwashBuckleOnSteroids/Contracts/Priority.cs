namespace Jesinity.SwashBuckleOnSteroids.Contracts;

/// <summary>Workshop scheduling priority, serialized as a case-sensitive enum name in examples.</summary>
public enum Priority
{
    /// <summary>Plan the work during the next available service slot.</summary>
    Routine,
    /// <summary>Schedule the work before routine maintenance.</summary>
    Urgent
}
