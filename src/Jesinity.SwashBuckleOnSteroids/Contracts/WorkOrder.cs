namespace Jesinity.SwashBuckleOnSteroids.Contracts;

/// <summary>A maintenance work order. All timestamps use UTC.</summary>
/// <param name="Id">Unique work-order identifier.</param>
/// <param name="VehicleId">Fleet asset reference.</param>
/// <param name="Description">Maintenance instructions.</param>
/// <param name="Priority">Workshop priority.</param>
/// <param name="OdometerKm">Odometer at creation, in kilometres.</param>
/// <param name="Status">Current lifecycle state.</param>
/// <param name="CreatedAt">UTC creation timestamp.</param>
/// <param name="CompletedAt">UTC completion timestamp, or null while open.</param>
public sealed record WorkOrder(Guid Id, string VehicleId, string Description, Priority Priority,
    int OdometerKm, WorkOrderStatus Status, DateTimeOffset CreatedAt, DateTimeOffset? CompletedAt);
