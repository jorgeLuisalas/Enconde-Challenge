using MediatR;

namespace EncodeChallenge.Application.Tasks.GetTasks;

public sealed record GetTasksQuery : IRequest<IReadOnlyList<TaskListItem>>;
