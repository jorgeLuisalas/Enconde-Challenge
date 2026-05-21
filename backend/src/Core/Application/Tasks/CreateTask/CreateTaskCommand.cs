using MediatR;
using EncodeChallenge.Application.Tasks.GetTasks;

namespace EncodeChallenge.Application.Tasks.CreateTask;

public sealed record CreateTaskCommand(string Title, string? Description) : IRequest<TaskListItem>;
