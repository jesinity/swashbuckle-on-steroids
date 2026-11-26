using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Jesinity.SwashBuckleOnSteroids.Tests;

public sealed class ContractTests
{
    private const string Seed = "11111111-1111-4111-8111-111111111111";
    private const string Valid = """{"vehicleId":"VAN-042","description":"Replace front brake pads","priority":"Urgent","odometerKm":82450}""";

    [Fact]
    public async Task OpenApiContainsMarkdownImagesTypedExamplesAndClosedProblems()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        var json = await client.GetStringAsync("/swagger/v1/swagger.json");
        var spec = JsonNode.Parse(json)!;
        Assert.Contains("/docs-assets/work-order-flow.png", spec["info"]!["description"]!.GetValue<string>());
        Assert.DoesNotContain("additionalProp1", json);
        var schemas = spec["components"]!["schemas"]!;
        var problem = schemas["ApiProblemDetails"]!;
        Assert.False(problem["additionalProperties"]!.GetValue<bool>());
        Assert.Null(problem["properties"]!["extensions"]);
        Assert.Equal(new[] { "code", "detail", "errors", "instance", "status", "title", "traceId", "type" },
            problem["properties"]!.AsObject().Select(p => p.Key).Order().ToArray());
        Assert.EndsWith("/FieldViolation", problem["properties"]!["errors"]!["items"]!["$ref"]!.GetValue<string>());
        Assert.Equal(8, problem["required"]!.AsArray().Count);
        Assert.Equal(3, spec["paths"]!.AsObject().Count);
        Assert.Single(spec["tags"]!.AsArray());
        Assert.Equal("WorkOrders", spec["tags"]![0]!["name"]!.GetValue<string>());
        var count = 0;
        foreach (var path in spec["paths"]!.AsObject())
        foreach (var method in path.Value!.AsObject())
        {
            count++;
            var operation = method.Value!;
            Assert.NotEmpty(operation["summary"]!.GetValue<string>());
            Assert.Contains("```sh", operation["description"]!.GetValue<string>());
            foreach (var response in operation["responses"]!.AsObject())
            {
                var status = int.Parse(response.Key);
                var content = response.Value!["content"]!.AsObject();
                var media = status >= 400 ? "application/problem+json" : "application/json";
                Assert.Single(content);
                var example = content[media]!["example"];
                Assert.NotNull(example);
                if (status >= 400)
                {
                    Assert.Equal(status, example!["status"]!.GetValue<int>());
                    Assert.Equal(path.Key.Replace("{id}", Seed), example["instance"]!.GetValue<string>());
                    Assert.All(example.AsObject(), field => Assert.NotNull(problem["properties"]![field.Key]));
                }
            }
        }
        Assert.Equal(4, count);
        var post = spec["paths"]!["/api/work-orders"]!["post"]!;
        Assert.NotNull(post["responses"]!["201"]!["headers"]!["Location"]);
        Assert.Contains("work-order-flow.png", post["description"]!.GetValue<string>());
        var examples = post["requestBody"]!["content"]!["application/json"]!["examples"]!.AsObject();
        Assert.Equal(2, examples.Count);
        foreach (var example in examples)
        {
            var response = await client.PostAsync("/api/work-orders", Body(example.Value!["value"]!.ToJsonString()));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
        Assert.Equal("string", schemas["Priority"]!["type"]!.GetValue<string>());
        Assert.NotNull(schemas["CreateWorkOrderRequest"]!["properties"]!["vehicleId"]!["pattern"]);
        Assert.Contains("swagger-ui-bundle.js", await client.GetStringAsync("/swagger/index.html"));
        Assert.Contains("swagger-theme.css", await client.GetStringAsync("/swagger/index.html"));
        var image = await client.GetAsync("/docs-assets/work-order-flow.png");
        Assert.Equal("image/png", image.Content.Headers.ContentType!.MediaType);
        Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, (await image.Content.ReadAsByteArrayAsync())[..8]);
    }

    [Fact]
    public async Task SeedResponseMatchesItsPublishedExample()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        var spec = JsonNode.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"))!;
        var example = spec["paths"]!["/api/work-orders/{id}"]!["get"]!["responses"]!["200"]!["content"]!["application/json"]!["example"]!;
        var actual = JsonNode.Parse(await client.GetStringAsync($"/api/work-orders/{Seed}"));
        Assert.True(JsonNode.DeepEquals(example, actual));
    }

    [Fact]
    public async Task CreateReadCompleteAndConflictHaveConsistentContracts()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        var created = await client.PostAsync("/api/work-orders", Body(Valid));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        var order = JsonNode.Parse(await created.Content.ReadAsStringAsync())!;
        Assert.Equal("Open", order["status"]!.GetValue<string>());
        Assert.Null(order["completedAt"]);
        var fetched = JsonNode.Parse(await client.GetStringAsync(created.Headers.Location));
        Assert.True(JsonNode.DeepEquals(order, fetched));
        var path = $"/api/work-orders/{order["id"]!.GetValue<string>()}/complete";
        var completed = await client.PostAsync(path, null);
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        var result = JsonNode.Parse(await completed.Content.ReadAsStringAsync())!;
        Assert.Equal("Completed", result["status"]!.GetValue<string>());
        Assert.NotNull(result["completedAt"]);
        await AssertProblem(await client.PostAsync(path, null), 409, "work_order_already_completed", path);
        var filtered = await client.GetFromJsonAsync<JsonArray>("/api/work-orders?status=Completed");
        Assert.Single(filtered!);
    }

    [Fact]
    public async Task ConcurrentCompletionOnlySucceedsOnce()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        var results = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => client.PostAsync($"/api/work-orders/{Seed}/complete", null)));
        Assert.Single(results, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Equal(7, results.Count(response => response.StatusCode == HttpStatusCode.Conflict));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("")]
    [InlineData("{\"vehicleId\":\"bad\",\"description\":\"Replace brake pads\",\"odometerKm\":12}")]
    [InlineData("{\"vehicleId\":\"VAN-042\",\"description\":\"   \",\"odometerKm\":12}")]
    [InlineData("{\"vehicleId\":\"VAN-042\",\"description\":\"Replace brake pads\",\"odometerKm\":-1}")]
    [InlineData("{\"vehicleId\":\"VAN-042\",\"description\":\"Replace brake pads\",\"odometerKm\":2000001}")]
    [InlineData("{\"vehicleId\":\"VAN-042\",\"description\":\"Replace brake pads\",\"odometerKm\":null}")]
    [InlineData("{\"vehicleId\":\"VAN-042\",\"description\":\"Replace brake pads\",\"odometerKm\":12,\"priority\":1}")]
    [InlineData("{\"vehicleId\":\"VAN-042\",\"description\":\"Replace brake pads\",\"odometerKm\":12,\"priority\":\"Immediate\"}")]
    public async Task InvalidBodiesUseTypedValidationProblems(string body)
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        var error = await AssertProblem(await client.PostAsync("/api/work-orders", Body(body)), 400,
            "validation_failed", "/api/work-orders");
        Assert.NotEmpty(error["errors"]!.AsArray());
        Assert.All(error["errors"]!.AsArray(), field =>
        {
            Assert.NotEmpty(field!["field"]!.GetValue<string>());
            Assert.NotEmpty(field["message"]!.GetValue<string>());
        });
    }

    [Theory]
    [InlineData("GET", "/api/work-orders/not-a-uuid", 400, "validation_failed")]
    [InlineData("GET", "/api/work-orders?status=Imaginary", 400, "validation_failed")]
    [InlineData("GET", "/api/work-orders?status=99", 400, "validation_failed")]
    [InlineData("GET", "/api/work-orders/00000000-0000-0000-0000-000000000000", 404, "work_order_not_found")]
    [InlineData("POST", "/api/work-orders/00000000-0000-0000-0000-000000000000/complete", 404, "work_order_not_found")]
    [InlineData("GET", "/not-an-endpoint", 404, "route_not_found")]
    [InlineData("DELETE", "/api/work-orders", 405, "method_not_allowed")]
    public async Task BindingRoutingAndApplicationErrorsShareTheContract(string method, string path, int status, string code)
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        await AssertProblem(await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path)),
            status, code, path.Split('?')[0]);
    }

    [Fact]
    public async Task UnsupportedContentTypeUsesTheSameProblem()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        await AssertProblem(await client.PostAsync("/api/work-orders", new StringContent(Valid)),
            415, "unsupported_media_type", "/api/work-orders");
    }

    [Fact]
    public async Task UnexpectedExceptionsNeverExposeInternalDetails()
    {
        await using var app = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, FailureFilter>()));
        using var client = app.CreateClient();
        var error = await AssertProblem(await client.GetAsync("/__test/failure"), 500, "internal_error", "/__test/failure");
        Assert.DoesNotContain("private-internal-detail", error.ToJsonString());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2000000)]
    public async Task OdometerBoundariesAndDefaultPriorityAreAccepted(int reading)
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient();
        var response = await client.PostAsJsonAsync("/api/work-orders",
            new { vehicleId = "VAN-042", description = "Check brake pads", odometerKm = reading });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.Equal("Routine", order["priority"]!.GetValue<string>());
    }

    private static StringContent Body(string json) => new(json, Encoding.UTF8, "application/json");

    private static async Task<JsonNode> AssertProblem(HttpResponseMessage response, int status, string code, string path)
    {
        Assert.Equal(status, (int)response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var problem = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.Equal(status, problem["status"]!.GetValue<int>());
        Assert.Equal(code, problem["code"]!.GetValue<string>());
        Assert.Equal(path, problem["instance"]!.GetValue<string>());
        Assert.Equal("about:blank", problem["type"]!.GetValue<string>());
        Assert.NotEmpty(problem["traceId"]!.GetValue<string>());
        Assert.Equal(8, problem.AsObject().Count);
        Assert.NotNull(problem["errors"]);
        return problem;
    }

    private sealed class FailureFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Use((context, nextMiddleware) => context.Request.Path == "/__test/failure"
                ? throw new InvalidOperationException("private-internal-detail") : nextMiddleware(context));
        };
    }
}
