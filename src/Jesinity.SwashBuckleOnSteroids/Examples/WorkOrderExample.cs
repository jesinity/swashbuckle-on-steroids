using Jesinity.SwashBuckleOnSteroids.Contracts;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Deterministic synthetic example matching the initial seed order.</summary>
public sealed class WorkOrderExample : IExamplesProvider<WorkOrder>
{
    /// <inheritdoc />
    public WorkOrder GetExamples() => new(Guid.Parse("11111111-1111-4111-8111-111111111111"),
        "VAN-042", "Replace front brake pads", Priority.Urgent, 82450, WorkOrderStatus.Open,
        DateTimeOffset.Parse("2026-11-26T09:00:00Z"), null);
}
