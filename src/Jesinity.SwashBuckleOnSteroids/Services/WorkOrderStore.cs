using Jesinity.SwashBuckleOnSteroids.Contracts;

namespace Jesinity.SwashBuckleOnSteroids.Services;

/// <summary>Thread-safe, process-local demo store. Data resets when the application restarts.</summary>
public sealed class WorkOrderStore
{
    private readonly object gate = new();
    private readonly Dictionary<Guid, WorkOrder> orders = new()
    {
        [Guid.Parse("11111111-1111-4111-8111-111111111111")] = new(
            Guid.Parse("11111111-1111-4111-8111-111111111111"), "VAN-042", "Replace front brake pads",
            Priority.Urgent, 82450, WorkOrderStatus.Open,
            DateTimeOffset.Parse("2026-11-26T09:00:00Z"), null)
    };

    /// <summary>Returns a stable snapshot, ordered by creation time and identifier.</summary>
    public WorkOrder[] List(WorkOrderStatus? status)
    {
        lock (gate) return orders.Values.Where(order => status is null || order.Status == status)
            .OrderBy(order => order.CreatedAt).ThenBy(order => order.Id).ToArray();
    }

    /// <summary>Finds one order, or returns null.</summary>
    public WorkOrder? Get(Guid id) { lock (gate) return orders.GetValueOrDefault(id); }

    /// <summary>Creates a new order with a server-assigned identifier and UTC timestamp.</summary>
    public WorkOrder Create(CreateWorkOrderRequest request)
    {
        var order = new WorkOrder(Guid.NewGuid(), request.VehicleId, request.Description,
            request.Priority, request.OdometerKm!.Value, WorkOrderStatus.Open, DateTimeOffset.UtcNow, null);
        lock (gate) orders.Add(order.Id, order);
        return order;
    }

    /// <summary>Atomically completes an existing order once.</summary>
    public (WorkOrder? Order, bool AlreadyCompleted) Complete(Guid id)
    {
        lock (gate)
        {
            if (!orders.TryGetValue(id, out var order)) return (null, false);
            if (order.Status == WorkOrderStatus.Completed) return (order, true);
            order = order with { Status = WorkOrderStatus.Completed, CompletedAt = DateTimeOffset.UtcNow };
            orders[id] = order;
            return (order, false);
        }
    }
}
