using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Swagger;

/// <summary>Combines XML summaries, Markdown narratives, typed examples and precise error schemas.</summary>
public static class DocumentationExtensions
{
    /// <summary>Registers documentation generation; assets are resolved from the application directory.</summary>
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerExamplesFromAssemblyOf<Program>();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Jesinity.SwashBuckleOnSteroids",
                Version = "v1",
                Description = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Docs", "Overview.md"))
            });
            options.IncludeXmlComments(typeof(Program).Assembly, includeControllerXmlComments: true);
            options.EnableAnnotations();
            options.ExampleFilters();
            options.SchemaFilter<ProblemDetailsSchemaFilter>();
            options.OperationFilter<MarkdownOperationFilter>();
            options.OperationFilter<ResponseContractFilter>();
        });
        return services;
    }
}
