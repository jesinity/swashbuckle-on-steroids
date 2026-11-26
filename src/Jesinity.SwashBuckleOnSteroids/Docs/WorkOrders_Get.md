## Read one maintenance task

Use the UUID from the creation response or its `Location` header.
On a fresh process, `11111111-1111-4111-8111-111111111111` identifies the seed order.

| Parameter | Required | Format |
| --- | --- | --- |
| `id` (path) | Yes | UUID; malformed values return 400 |

```sh
curl -sS http://localhost:5080/api/work-orders/11111111-1111-4111-8111-111111111111
```

**200** — current order, including `status` and nullable `completedAt`.
**400** — malformed UUID. **404** — valid UUID without a corresponding order.
**500** — unexpected failure. Reads do not change the order.
