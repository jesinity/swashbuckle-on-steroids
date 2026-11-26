using Jesinity.SwashBuckleOnSteroids.Contracts;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Examples;

/// <summary>Named examples appear in Swagger UI's request example selector.</summary>
public sealed class CreateWorkOrderExamples : IMultipleExamplesProvider<CreateWorkOrderRequest>
{
    /// <inheritdoc />
    public IEnumerable<SwaggerExample<CreateWorkOrderRequest>> GetExamples()
    {
        yield return SwaggerExample.Create("urgent-brakes", "Urgent brake maintenance",
            "A van needs brake work before its next shift.", new CreateWorkOrderRequest
            { VehicleId = "VAN-042", Description = "Replace front brake pads", Priority = Priority.Urgent, OdometerKm = 82450 });
        yield return SwaggerExample.Create("routine-service", "Routine scheduled service",
            "A truck is ready for its regular service interval.", new CreateWorkOrderRequest
            { VehicleId = "TRK-017", Description = "Replace engine oil and filter", Priority = Priority.Routine, OdometerKm = 120000 });
    }
}
