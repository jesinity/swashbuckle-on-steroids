using System.ComponentModel.DataAnnotations;
using Jesinity.SwashBuckleOnSteroids.Contracts;
using Jesinity.SwashBuckleOnSteroids.Errors;
using Jesinity.SwashBuckleOnSteroids.Examples;
using Jesinity.SwashBuckleOnSteroids.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace Jesinity.SwashBuckleOnSteroids.Controllers;

/// <summary>Explore a complete maintenance workflow using synthetic fleet data.</summary>
[ApiController]
[Route("api/work-orders")]
[ProducesResponseType<ApiProblemDetails>(500)]
[SwaggerResponseExample(500, typeof(InternalErrorExample))]
public sealed class WorkOrdersController(WorkOrderStore store) : ControllerBase
{
    /// <summary>Browse the workshop queue.</summary>
    /// <param name="status">Optional state filter: Open or Completed. Omit to include both.</param>
    [HttpGet]
    [SwaggerOperation(OperationId = "ListWorkOrders", Tags = ["WorkOrders"])]
    [ProducesResponseType<WorkOrder[]>(200)]
    [ProducesResponseType<ApiProblemDetails>(400)]
    [SwaggerResponseExample(200, typeof(WorkOrderListExample))]
    [SwaggerResponseExample(400, typeof(QueryValidationExample))]
    public ActionResult<WorkOrder[]> List([FromQuery, EnumDataType(typeof(WorkOrderStatus))] WorkOrderStatus? status = null)
        => Ok(store.List(status));

    /// <summary>Inspect one work order.</summary>
    /// <param name="id">Work-order UUID. Try 11111111-1111-4111-8111-111111111111.</param>
    [HttpGet("{id}")]
    [SwaggerOperation(OperationId = "GetWorkOrder", Tags = ["WorkOrders"])]
    [ProducesResponseType<WorkOrder>(200)]
    [ProducesResponseType<ApiProblemDetails>(400)]
    [ProducesResponseType<ApiProblemDetails>(404)]
    [SwaggerResponseExample(200, typeof(WorkOrderExample))]
    [SwaggerResponseExample(400, typeof(IdentifierValidationExample))]
    [SwaggerResponseExample(404, typeof(NotFoundExample))]
    public ActionResult<WorkOrder> Get(Guid id) => store.Get(id) is { } order
        ? Ok(order)
        : ApiProblems.Result(ApiProblems.Create(HttpContext, 404, "work_order_not_found", "The requested work order does not exist."));

    /// <summary>Schedule maintenance for a vehicle.</summary>
    /// <param name="request">Vehicle, maintenance instructions, priority and odometer reading.</param>
    [HttpPost]
    [Consumes("application/json")]
    [SwaggerOperation(OperationId = "CreateWorkOrder", Tags = ["WorkOrders"])]
    [ProducesResponseType<WorkOrder>(201)]
    [ProducesResponseType<ApiProblemDetails>(400)]
    [ProducesResponseType<ApiProblemDetails>(415)]
    [SwaggerRequestExample(typeof(CreateWorkOrderRequest), typeof(CreateWorkOrderExamples))]
    [SwaggerResponseExample(201, typeof(WorkOrderExample))]
    [SwaggerResponseExample(400, typeof(ValidationProblemExample))]
    [SwaggerResponseExample(415, typeof(UnsupportedMediaTypeExample))]
    public ActionResult<WorkOrder> Create([FromBody] CreateWorkOrderRequest request)
    {
        var order = store.Create(request);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    /// <summary>Mark an open work order as completed.</summary>
    /// <param name="id">UUID of the order to complete.</param>
    [HttpPost("{id}/complete")]
    [SwaggerOperation(OperationId = "CompleteWorkOrder", Tags = ["WorkOrders"])]
    [ProducesResponseType<WorkOrder>(200)]
    [ProducesResponseType<ApiProblemDetails>(400)]
    [ProducesResponseType<ApiProblemDetails>(404)]
    [ProducesResponseType<ApiProblemDetails>(409)]
    [SwaggerResponseExample(200, typeof(CompletedWorkOrderExample))]
    [SwaggerResponseExample(400, typeof(IdentifierValidationExample))]
    [SwaggerResponseExample(404, typeof(NotFoundExample))]
    [SwaggerResponseExample(409, typeof(ConflictExample))]
    public ActionResult<WorkOrder> Complete(Guid id)
    {
        var (order, alreadyCompleted) = store.Complete(id);
        if (order is null) return ApiProblems.Result(ApiProblems.Create(HttpContext, 404,
            "work_order_not_found", "The requested work order does not exist."));
        if (alreadyCompleted) return ApiProblems.Result(ApiProblems.Create(HttpContext, 409,
            "work_order_already_completed", "This work order is already completed. Read its current state before retrying."));
        return Ok(order);
    }
}
