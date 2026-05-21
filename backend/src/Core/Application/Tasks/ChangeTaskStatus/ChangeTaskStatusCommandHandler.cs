using MediatR;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Application.Contracts.Services;
using EncodeChallenge.Application.Exceptions;
using EncodeChallenge.Application.Tasks.GetTasks;

namespace EncodeChallenge.Application.Tasks.ChangeTaskStatus;

public sealed class ChangeTaskStatusCommandHandler : IRequestHandler<ChangeTaskStatusCommand, TaskListItem>
{
    private readonly ITaskRepository _tasks;
    private readonly ITaskPolicyService _taskPolicy;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeTaskStatusCommandHandler(
        ITaskRepository tasks,
        ITaskPolicyService taskPolicy,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _taskPolicy = taskPolicy;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskListItem> Handle(ChangeTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.TaskId, cancellationToken);

        if (task is null)
            throw new NotFoundException("No se encontró la tarea solicitada.");

        _taskPolicy.EnsureBelongsToCurrentTeam(task);

        task.ChangeStatus(request.Status);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TaskListItem(
            task.Id,
            task.Title,
            task.Description,
            task.Status.ToString(),
            task.CreatedByUserId,
            task.CreatedByUser.Name,
            task.CreatedAtUtc,
            task.CreatedByUserId == _currentUser.UserId);
    }
}
