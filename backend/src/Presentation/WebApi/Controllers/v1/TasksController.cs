using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EncodeChallenge.Application.Tasks.ChangeTaskStatus;
using EncodeChallenge.Application.Tasks.CreateTask;
using EncodeChallenge.Application.Tasks.DeleteTask;
using EncodeChallenge.Application.Tasks.GetTasks;
using DomainTaskStatus = EncodeChallenge.Domain.Enums.TaskStatus;

namespace EncodeChallenge.WebApi.Controllers.v1;

[ApiController]
[Authorize]
[Route("tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskListItem>>> GetTasks(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetTasksQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<TaskListItem>> Create(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new CreateTaskCommand(request.Title, request.Description), cancellationToken);
        return CreatedAtAction(nameof(GetTasks), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult<TaskListItem>> ChangeStatus(Guid id, ChangeTaskStatusRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<DomainTaskStatus>(request.Status, ignoreCase: true, out var status))
            return BadRequest(new { message = "Estado inválido. Usá Pending, InProgress o Done." });

        var response = await _mediator.Send(new ChangeTaskStatusCommand(id, status), cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteTaskCommand(id), cancellationToken);
        return NoContent();
    }
}
