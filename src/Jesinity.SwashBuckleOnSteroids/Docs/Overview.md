# A contract worth exploring

**Four endpoints. A complete workflow. Documentation that ships with the API.**

This workshop demonstrates how XML comments, Markdown, annotated typed examples
and schema filters combine into a useful OpenAPI contract on **.NET 10**.
All vehicles and work orders are synthetic. There is no authentication or external service.
The in-memory queue resets on every restart; it is an educational application.

## From request to work order

<img src="/docs-assets/work-order-flow.png" alt="Create a work order: invalid input returns 400; valid input returns 201. Read it with GET, then complete it. Missing orders return 404 and repeated completion returns 409." width="1100" />

The PNG is served by this application from `wwwroot/docs-assets`.
Its **image reference is part of this OpenAPI description**; the pixels remain a separate
HTTP resource. An offline or externally hosted viewer must also host the asset or rewrite
this root-relative URL. For an application mounted under a path prefix, adjust the image
URL to that public prefix. Swagger's spec and stylesheet URLs are relative to the UI.

## Try the happy path

1. Expand **GET /api/work-orders** to see the initial queue.
2. Expand **POST /api/work-orders** and select **urgent-brakes** or **routine-service**.
3. Execute the request. Copy the generated `id` or follow the **Location** header.
4. Read the order, then complete it. Completing it again demonstrates a **409**.

| Convention | Contract |
| --- | --- |
| JSON | camelCase properties; named string enums (`Routine`, `Urgent`, `Open`, `Completed`) |
| Time | ISO 8601 UTC; `completedAt` is null until completion |
| Distance | Integer kilometres, including zero; never confused with missing values |
| Success | `application/json`; creation returns 201 and a Location header |
| Errors | `application/problem+json`, including validation and unexpected failures |
| Collections | Ordered by creation time, then UUID; an empty result is `[]` |

## Errors you can code against

Every error has `type`, `title`, `status`, `detail`, `instance`, `code`, `traceId` and `errors`.
`type` is `about:blank`, so `title` is the standard HTTP status phrase.
Use the stable **code** for application logic. Use **traceId** when investigating logs.
The `errors` array contains typed `{ field, message }` violations; it is empty for other failures.
Model field names can be CLR-style (`VehicleId`); JSON parsing failures use paths such as `$`.

| HTTP | Code | Next step |
| --- | --- | --- |
| 400 | `validation_failed` | Correct the fields or malformed JSON; retry |
| 404 | `work_order_not_found` | Check the order identifier |
| 404 | `route_not_found` | Check the endpoint path |
| 405 | `method_not_allowed` | Use the documented HTTP verb |
| 409 | `work_order_already_completed` | Read the current state; do not repeat completion |
| 415 | `unsupported_media_type` | Send JSON with Content-Type: application/json |
| 500 | `internal_error` | Contact support with the traceId |

No stack trace or internal exception message is returned. Validation and framework errors
use the same contract as application errors. A schema filter removes the inherited
extension-data bag and closes the problem schema: all supported members are explicitly typed.

> **Example values are illustrative.** The initial seed matches the GET example on a fresh
> process. POST generates a new UUID and current UTC time; trace IDs also vary per request.

## How this documentation is assembled

`Docs/*.md` → operation descriptions · XML comments → summaries and field descriptions ·
`Examples/*` → annotated request/response payloads · schema filters → precise ProblemDetails.

The image, Markdown and XML ship in the publish output. Swagger is available in every
environment in this standalone demo at `/swagger/index.html` and `/swagger/v1/swagger.json`.
