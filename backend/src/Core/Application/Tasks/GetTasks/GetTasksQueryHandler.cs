using MediatR;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Persistence;

namespace EncodeChallenge.Application.Tasks.GetTasks;

public sealed class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, IReadOnlyList<TaskListItem>>
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;

    public GetTasksQueryHandler(ITaskRepository tasks, ICurrentUser currentUser)
    {
        _tasks = tasks;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<TaskListItem>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _tasks.GetByTeamIdAsync(_currentUser.TeamId, cancellationToken);

        return tasks
            .Select(task => new TaskListItem(
                task.Id,
                task.Title,
                task.Description,
                task.Status.ToString(),
                task.CreatedByUserId,
                task.CreatedByUser.Name,
                task.CreatedAtUtc,
                task.CreatedByUserId == _currentUser.UserId))
            .ToList();
    }
}
