using Jesinity.SwashBuckleOnSteroids.Errors;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Jesinity.SwashBuckleOnSteroids.Swagger;

/// <summary>Closes the error contract, preventing Swagger UI from inventing additionalProp1/2/3.</summary>
public sealed class ProblemDetailsSchemaFilter : ISchemaFilter
{
    /// <inheritdoc />
    public void Apply(IOpenApiSchema schemaModel, SchemaFilterContext context)
    {
        if (context.Type != typeof(ApiProblemDetails) || schemaModel is not OpenApiSchema schema) return;
        // ProblemDetails.Extensions is JSON extension data, not a nested wire property.
        // All supported extension members are real, typed properties on ApiProblemDetails.
        schema.Properties?.Remove("extensions");
        schema.AdditionalProperties = null;
        schema.AdditionalPropertiesAllowed = false;
        schema.Required = new HashSet<string>
        { "type", "title", "status", "detail", "instance", "code", "traceId", "errors" };
    }
}
