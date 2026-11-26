using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Jesinity.SwashBuckleOnSteroids.Swagger;

/// <summary>Loads Docs/Controller_Action.md once and uses it as the operation description.</summary>
public sealed class MarkdownOperationFilter : IOperationFilter
{
    private static readonly IReadOnlyDictionary<string, string> Documents = Directory
        .GetFiles(Path.Combine(AppContext.BaseDirectory, "Docs"), "*.md")
        .ToDictionary(file => Path.GetFileNameWithoutExtension(file), File.ReadAllText, StringComparer.Ordinal);

    /// <inheritdoc />
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var controller = context.MethodInfo.DeclaringType!.Name;
        if (controller.EndsWith("Controller", StringComparison.Ordinal)) controller = controller[..^10];
        var key = $"{controller}_{context.MethodInfo.Name}";
        // Missing documentation is a build/test failure, never a silent empty operation.
        operation.Description = Documents.TryGetValue(key, out var markdown) ? markdown
            : throw new InvalidOperationException($"Missing documentation: Docs/{key}.md");
    }
}
