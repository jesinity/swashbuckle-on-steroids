# Agent handoff and local operational status

Last updated: **27 November 2026**.

## Scope and implementation

Standalone repository `swashbuckle-on-steroids`, application/namespace
`Jesinity.SwashBuckleOnSteroids`, targeting .NET 10. The repository was empty before
this implementation.

Documentation combines controller/action Markdown, typed annotated examples, closed
ProblemDetails schemas and static images. The application uses Swashbuckle 11.0.1,
Filters 11.0.0 and Annotations 11.0.1 for explicit operation metadata.
OpenAPI is served as 3.0 by default.

Four controller actions demonstrate list, get, create and complete. The store is locked,
process-local and seeded with synthetic data. Errors share ApiProblemDetails with explicit
code, traceId and typed violations. No external service, authentication or persistence.

The built-in image generation tool produced `wwwroot/docs-assets/work-order-flow.png`.
Its prompt is recorded in `image-prompt.txt`. The Markdown overview and creation operation
embed the same local image with an HTML img reference.

## Verification

- Release build and **26 HTTP/contract tests** passed using SDK 10.0.100, with warnings
  treated as errors. Tests cover generated schemas/examples, validation, malformed JSON,
  routing/media-type failures, missing resources, conflicts, concurrent completion and
  safe unexpected errors injected only by the tests.
- Published application launched from `/tmp` in Production: API, OpenAPI, Markdown,
  typed examples, stylesheet and PNG checks passed through `scripts/verify-published.sh`.
- Swagger UI was inspected in the browser; the flow diagram renders inside the generated
  OpenAPI introduction. The named request examples and concrete error payloads are in
  the generated specification. An empty extra controller tag found during visual review
  was removed by aligning the annotated operation tags with the XML controller tag.
- During the initial implementation, no remote pipeline, deployment, commit or push
  was performed. The generated OpenAPI export lives at `artifacts/openapi.json` and
  is intentionally ignored by Git.

## Documentation cleanup — 27 November 2026

Removed references to private projects and source implementations from the README and
project documentation. Documentation describes this standalone application directly.
A local text scan and whitespace checks passed; runtime code was unchanged and tests
were not rerun for this documentation-only edit.

## Continue

Run `dotnet test Jesinity.SwashBuckleOnSteroids.slnx -c Release`, then
`DOTNET=/Users/Administrator/.dotnet/dotnet bash scripts/verify-published.sh` on the original
machine. Use plain `dotnet` on machines whose default command selects .NET 10.
See README and documentation-guide.md for extension points and image hosting limitations.

A local preview was started on `http://127.0.0.1:5080/swagger/index.html`; this is ephemeral,
not a deployed service. To start a fresh preview use the launch profile documented in README.
