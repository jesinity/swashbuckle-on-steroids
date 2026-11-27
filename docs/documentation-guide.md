# Documentation that travels with the application

## Add an endpoint

Add an action to `WorkOrdersController`, or create another `[ApiController]`. Declare real
status codes using `ProducesResponseType<T>`, a short XML summary, parameter descriptions
and a stable `SwaggerOperation` operation ID. Create `Docs/<Controller>_<Action>.md`, excluding
the `Controller` suffix. The filter fails generation if a document is missing.

Use one typed provider per payload scenario and attach it using `SwaggerRequestExample`
or `SwaggerResponseExample`. `IMultipleExamplesProvider<T>` adds a named selector. Providers
must use synthetic fixed data and must not call the store. Keep providers independent of
runtime seed construction so tests can catch divergence. Collection endpoints need array
examples; bodyless endpoints need parameter examples, not invented request bodies.

The XML file provides schema property descriptions, DataAnnotations provide constraints,
and the enum converter aligns JSON with the named enum schemas. `Docs/*.md` files are loaded
from `AppContext.BaseDirectory`, cached once, and included in build and publish output.

## ProblemDetails without placeholder properties

ASP.NET's `ProblemDetails.Extensions` is an open JSON extension-data dictionary. A naïve
schema may allow arbitrary properties and Swagger UI then invents placeholder keys.
The schema filter removes `extensions` and sets `AdditionalPropertiesAllowed` to false.
The supported extensions are declared as actual typed properties:
`code`, `traceId`, `errors: FieldViolation[]`.

Runtime code never populates `Extensions`. The schema filter removes the inherited bag,
sets `additionalProperties: false`, and marks all eight emitted members as required. A
single factory handles controller results, automatic model validation, framework status
pages and unexpected exceptions. Tests check both schema and real JSON, including a 500
raised by test-only middleware; no diagnostic failure route ships in the application.

Error examples are typed, annotated and contextualized to the operation path. The 400
examples use vehicle validation for creation, query binding for listing and UUID binding
for single-order operations. All use the same typed `errors` entries. The filter normalizes documented error media types
to `application/problem+json` and successful payloads to `application/json`.

## Images in OpenAPI

The Markdown embeds an HTML image reference. `app.UseStaticFiles()` serves the PNG
from `wwwroot/docs-assets/work-order-flow.png`:

```html
<img src="/docs-assets/work-order-flow.png" alt="Work-order lifecycle and errors" width="1000" />
```

The Markdown becomes `info.description` and the creation operation's `description` in the
OpenAPI JSON. Swagger UI renders the image by requesting it separately. This is an HTML
image reference inside a Markdown description, not an OpenAPI extension or Mermaid block.
Markdown `![alt](/docs-assets/work-order-flow.png)` also works; HTML gives explicit width.

The static-file provider is rooted at `AppContext.BaseDirectory/wwwroot`, so an application
published and launched from an unrelated directory still serves the PNG and CSS. The Web
SDK copies wwwroot and the project explicitly retains these assets in build/publish output.
The smoke script fetches the actual image and validates its PNG signature.

Root-relative image URLs assume hosting at `/`. For reverse-proxy prefixes, change them to
the public prefix (or an explicit public asset URL). External viewers may resolve relative
URLs against their own host; provide/rewrite a public asset URL when exporting the spec.
Offline distribution must include the PNG. The README instead uses a repository-relative
image link, so Git hosts display it without a running application.

The generated diagram is an overview, not an exhaustive error matrix: completion can also
return 400 or 404, and every controller action documents 500. See the endpoint tables for
complete semantics. Image generation provenance and prompt are in `image-prompt.txt`.

## Verify the rendered contract

Tests inspect the served OpenAPI, named request examples, problem schema, response media
types, URI examples, Location header and real response fields. They exercise validation,
malformed JSON, missing bodies, enum errors, unknown routes, 405, 415, 404, 409 and safe 500s.
Run `scripts/verify-published.sh` to additionally catch missing Markdown/XML/static assets
outside the source tree. Swagger UI retains its native controls with a small CSS theme.
