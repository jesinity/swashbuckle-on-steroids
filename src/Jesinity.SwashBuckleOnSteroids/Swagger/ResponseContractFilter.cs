using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Jesinity.SwashBuckleOnSteroids.Swagger;

/// <summary>Aligns documented media types, contextual examples and response headers with HTTP behavior.</summary>
public sealed class ResponseContractFilter : IOperationFilter
{
    /// <inheritdoc />
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        foreach (var (status, response) in operation.Responses!)
        {
            if (response.Content is not { Count: > 0 } content) continue;
            var media = content.Values.First();
            content.Clear();
            content.Add(int.Parse(status) >= 400 ? "application/problem+json" : "application/json", media);
            if (int.Parse(status) >= 400 && media.Example is JsonObject example)
                example["instance"] = "/" + context.ApiDescription.RelativePath!.Split('?')[0]
                    .Replace("{id}", "11111111-1111-4111-8111-111111111111", StringComparison.Ordinal);
        }
        if (operation.Responses.TryGetValue("201", out var response201) && response201 is OpenApiResponse created)
        {
            created.Headers ??= new Dictionary<string, IOpenApiHeader>();
            created.Headers["Location"] = new OpenApiHeader
            {
                Description = "URL of the newly created work order. Follow it with GET.",
                Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = "uri-reference" }
            };
        }
        foreach (var parameter in operation.Parameters ?? [])
            if (parameter is OpenApiParameter concrete && concrete.Name == "id")
                concrete.Example = JsonValue.Create("11111111-1111-4111-8111-111111111111");
    }
}
