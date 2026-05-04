using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Application.Features.Tasks.CancelTask;
using AI.TaskProcessingPlatform.Application.Features.Tasks.CompleteTask;
using AI.TaskProcessingPlatform.Application.Features.Tasks.CreateTask;
using AI.TaskProcessingPlatform.Application.Features.Tasks.DeleteTask;
using AI.TaskProcessingPlatform.Application.Features.Tasks.GetTaskById;
using AI.TaskProcessingPlatform.Application.Features.Tasks.GetMyTasks;
using AI.TaskProcessingPlatform.Application.Features.Tasks.RetryTask;
using AI.TaskProcessingPlatform.Application.Features.Tasks.StartTask;
using AI.TaskProcessingPlatform.Application.Features.Tasks.UpdateTask;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UserOrAdmin")]
public class TasksController : ControllerBase
{
    private readonly ISender _sender;

    public TasksController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TaskListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<TaskListItemDto>>> GetMine(
        [FromQuery] DomainTaskStatus? status,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetMyTasksQuery(status), cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType<CreateTaskResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CreateTaskResponseDto>> Create(
        [FromBody] CreateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(
            new CreateTaskCommand(request.Type, request.CustomTypeName, request.InputData, request.StartedAt, request.CompletedAt),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = response.TaskId }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDetailsDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetTaskByIdQuery(id), cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TaskDetailsDto>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(
            new UpdateTaskCommand(id, request.Type, request.CustomTypeName, request.InputData, request.StartedAt, request.CompletedAt),
            cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}/retry")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TaskDetailsDto>> Retry(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new RetryTaskCommand(id), cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}/start")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TaskDetailsDto>> Start(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new StartTaskCommand(id), cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TaskDetailsDto>> Complete(
        [FromRoute] Guid id,
        [FromBody] CompleteTaskRequestDto? request,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new CompleteTaskCommand(id, request?.OutputData), cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TaskDetailsDto>> Cancel(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new CancelTaskCommand(id), cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteTaskCommand(id), cancellationToken);
        return NoContent();
    }
}
