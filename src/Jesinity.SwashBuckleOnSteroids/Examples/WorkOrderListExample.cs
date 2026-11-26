using Jesinity.SwashBuckleOnSteroids.Contracts;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Initial workshop queue; a real collection example rather than a single object.</summary>
public sealed class WorkOrderListExample : IExamplesProvider<WorkOrder[]>
{
    /// <inheritdoc />
    public WorkOrder[] GetExamples() => [new WorkOrderExample().GetExamples()];
}
