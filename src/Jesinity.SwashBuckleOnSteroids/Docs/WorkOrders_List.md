## Inspect the workshop queue

Return every order, or select one lifecycle state. The initial fixture contains one urgent
brake-maintenance order for **VAN-042** at **82,450 km**.

| Parameter | Required | Values / default |
| --- | --- | --- |
| `status` (query) | No | `Open` or `Completed`; omitted means both |

Results are ordered by `createdAt`, then `id`. This small demo does not paginate.
An empty queue or a filter with no matches returns **200** with `[]`, never 404.
Unknown enum values return **400**. Enum query binding is case-insensitive and accepts
defined numeric enum values; use the documented names in clients.

```sh
curl -sS 'http://localhost:5080/api/work-orders?status=Open'
```

**200** — JSON array of work orders. **400** — invalid filter. **500** — unexpected failure.
See the response schema for units, timestamps and nullable completion time.
