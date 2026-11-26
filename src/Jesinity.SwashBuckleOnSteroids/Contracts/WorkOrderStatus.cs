namespace Jesinity.SwashBuckleOnSteroids.Contracts;

/// <summary>The two states in the demonstration workflow.</summary>
public enum WorkOrderStatus
{
    /// <summary>The work is waiting to be completed.</summary>
    Open,
    /// <summary>The work has been completed; it cannot be completed again.</summary>
    Completed
}
