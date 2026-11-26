## Turn maintenance intent into a work order

Choose a **named request example** in the dropdown: urgent brakes for a van or routine
service for a truck. Both are typed C# providers attached with `SwaggerRequestExample`.

| Field | Required | Rules |
| --- | --- | --- |
| `vehicleId` | Yes | Three uppercase letters, hyphen, three digits: `VAN-042` |
| `description` | Yes | 5–200 characters; whitespace-only values are rejected |
| `priority` | No | `Routine` (default) or `Urgent`; integer JSON enum values are rejected |
| `odometerKm` | Yes | Integer, 0–2,000,000 inclusive; null is invalid |

```sh
curl -i http://localhost:5080/api/work-orders \
  -H 'Content-Type: application/json' \
  -d '{"vehicleId":"VAN-042","description":"Replace front brake pads","priority":"Urgent","odometerKm":82450}'
```

**201 Created** returns the order and a **Location** header pointing at its GET endpoint.
The server assigns the UUID, `Open` status and current UTC creation time. `completedAt`
starts as null. Repeating this POST creates another order: there is no idempotency key.

### Follow the flow

<img src="/docs-assets/work-order-flow.png" alt="Create, inspect and complete a work order, with typed error branches." width="1000" />

### Exercise validation

Change `vehicleId` to `van42` in the request above. The API returns **400** and a concrete
`errors` entry explaining the required format. Missing fields, an empty body and malformed
JSON also return the same problem shape. Unsupported Content-Type returns **415**;
unexpected failures return **500** without implementation details.

The **201 example** illustrates the shape using the fixed seed identity and timestamp;
your newly created identity and time will differ. Input enum names are case-insensitive.
