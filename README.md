# Jesinity.SwashBuckleOnSteroids

A runnable **.NET 10 / ASP.NET Core** workshop showing what a well-documented API can look
like with **Swashbuckle 11.0.1**, **Annotations 11.0.1** and **Filters 11.0.0**.

![Work-order request flow](src/Jesinity.SwashBuckleOnSteroids/wwwroot/docs-assets/work-order-flow.png)

## Run it

```sh
dotnet run --project src/Jesinity.SwashBuckleOnSteroids
```

Open [Swagger UI](http://localhost:5080/swagger/index.html) or the
[OpenAPI document](http://localhost:5080/swagger/v1/swagger.json).
The root URL redirects to Swagger. The launch profile selects port **5080**.
`global.json` selects an installed stable .NET 10 SDK. On the original development machine,
use `/Users/Administrator/.dotnet/dotnet` if the default command resolves an older SDK.

## Explore

| Endpoint | Demonstrates |
| --- | --- |
| `GET /api/work-orders` | Optional enum query, collection response, deterministic seed |
| `GET /api/work-orders/{id}` | UUID example, 200/400/404 responses |
| `POST /api/work-orders` | Named annotated request examples, validation, 201 + Location |
| `POST /api/work-orders/{id}/complete` | Atomic state transition, concrete 409 error example |

The seed is `11111111-1111-4111-8111-111111111111`. Create a new order, follow its Location,
complete it, then complete it again to inspect a conflict. Invalid JSON, missing fields,
wrong Content-Type, unknown paths and unsupported verbs all produce the same error shape.
There is deliberately no public endpoint to trigger an exception; tests inject one.

## The documentation recipe

1. **XML comments** describe types, properties, parameters and short operation summaries.
2. **Docs/Controller_Action.md** supplies rich narratives, tables, curl snippets and images.
3. **Examples/** contains deterministic `IExamplesProvider<T>` and `IMultipleExamplesProvider<T>`.
4. **Controller attributes** attach request/response providers and actual response types.
5. **ProblemDetailsSchemaFilter** removes the open extension bag and prohibits arbitrary
   properties. `code`, `traceId` and `errors` are declared on the real runtime DTO.
6. **ResponseContractFilter** aligns success/error content types and documents Location.
7. **wwwroot/docs-assets** serves the flow PNG and a small custom Swagger stylesheet.

This follows the DataExchangeService pattern: Markdown descriptions, annotated typed
examples, and the `RemoveExtensionsFromProblemDetailsFilter` idea. Here the extra fields
are also declared in the schema, so closing the schema does not exclude the real traceId.
See [the implementation guide](docs/documentation-guide.md) for extension points and images.

## Error contract

```json
{
  "type": "about:blank",
  "title": "Conflict",
  "status": 409,
  "detail": "This work order is already completed. Read its current state before retrying.",
  "instance": "/api/work-orders/11111111-1111-4111-8111-111111111111/complete",
  "code": "work_order_already_completed",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
  "errors": []
}
```

Errors are `application/problem+json`, with typed `{field,message}` entries for validation.
No generic `additionalProp1`, untyped extension dictionaries or exception stack traces.
`code` is stable; `traceId`, IDs and creation/completion times vary at runtime.

## Verify and publish

```sh
dotnet test Jesinity.SwashBuckleOnSteroids.slnx -c Release
dotnet publish src/Jesinity.SwashBuckleOnSteroids -c Release -o artifacts/publish
bash scripts/verify-published.sh
```

The smoke script publishes, launches from a temporary directory outside the source tree,
and checks Swagger, Markdown, examples, the stylesheet and the PNG. It requires Python 3,
curl and a free loopback port (default 5087; override with `PORT`). Set `DOTNET` to select an
explicit SDK executable. It writes `artifacts/openapi.json` as a generated export.

All Markdown, XML, CSS and image assets ship with publish output. The OpenAPI description
contains an image URL, **not embedded image bytes**. External/offline consumers must also
host the image or rewrite the URL. See [image details](docs/documentation-guide.md#images-in-openapi).

## Scope

An intentionally small, single-process demo: no persistence, authentication, deployment or
external integrations. Swagger is exposed in every environment. The queue resets on restart.
This application is independent of the Predictive Maintenance service and its delivery pipeline.

## References

- [Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [Example filters](https://github.com/mattfrear/Swashbuckle.AspNetCore.Filters)
- [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457)
