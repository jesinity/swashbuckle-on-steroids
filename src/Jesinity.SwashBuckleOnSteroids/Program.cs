using System.Text.Json.Serialization;
using Jesinity.SwashBuckleOnSteroids.Errors;
using Jesinity.SwashBuckleOnSteroids.Services;
using Jesinity.SwashBuckleOnSteroids.Swagger;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressMapClientErrors = true;
    options.InvalidModelStateResponseFactory = context =>
        ApiProblems.Result(ApiProblems.Validation(context));
});
builder.Services.AddSingleton<WorkOrderStore>();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddApiDocumentation();

var app = builder.Build();
// Also used in Development: unexpected exceptions must retain the public error contract.
app.UseExceptionHandler();
app.UseStatusCodePages(async context =>
    await ApiProblems.WriteAsync(context.HttpContext,
        ApiProblems.ForStatus(context.HttpContext, context.HttpContext.Response.StatusCode)));
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(AppContext.BaseDirectory, "wwwroot"))
});
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "Jesinity · SwashBuckle on Steroids";
    options.SwaggerEndpoint("v1/swagger.json", "Maintenance workshop · v1");
    options.InjectStylesheet("../docs-assets/swagger-theme.css");
    options.DisplayRequestDuration();
    options.EnableFilter();
    options.EnableDeepLinking();
    options.DefaultModelsExpandDepth(-1);
});
app.MapGet("/", () => Results.Redirect("swagger/index.html")).ExcludeFromDescription();
app.MapControllers();
app.Run();

/// <summary>Application entry point, exposed for HTTP integration testing.</summary>
public partial class Program;
