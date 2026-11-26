## Finish the work, once

This endpoint atomically moves an order from **Open** to **Completed**, setting `completedAt`
to current UTC time. It takes an `id` path parameter in UUID format and **no request body**.

```sh
curl -i -X POST http://localhost:5080/api/work-orders/11111111-1111-4111-8111-111111111111/complete
```

**200** returns the updated work order. Run the same request again to see a **409** with
`code: work_order_already_completed`. This transition is not an idempotent success:
clients should read the current state before retrying after an uncertain response.

| Outcome | HTTP | Meaning |
| --- | --- | --- |
| Open order | 200 | Completion time recorded |
| Invalid UUID | 400 | Correct the identifier |
| Missing order | 404 | No order exists for this UUID |
| Already completed | 409 | The state transition is no longer permitted |
| Unexpected failure | 500 | Safe problem response; traceId correlates server logs |

Concurrent requests cannot both complete the same order: the store protects the state
transition with a lock. Data is process-local and disappears on restart.
