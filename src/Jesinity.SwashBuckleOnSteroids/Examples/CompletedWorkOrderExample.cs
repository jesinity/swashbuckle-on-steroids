using Jesinity.SwashBuckleOnSteroids.Contracts;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Completed variant of the seed order.</summary>
public sealed class CompletedWorkOrderExample : IExamplesProvider<WorkOrder>
{
    /// <inheritdoc />
    public WorkOrder GetExamples() => new WorkOrderExample().GetExamples() with
    { Status = WorkOrderStatus.Completed, CompletedAt = DateTimeOffset.Parse("2026-11-26T11:30:00Z") };
}
