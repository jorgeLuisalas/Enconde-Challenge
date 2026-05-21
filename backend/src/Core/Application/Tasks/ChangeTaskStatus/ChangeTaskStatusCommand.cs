using MediatR;
using EncodeChallenge.Application.Tasks.GetTasks;
using DomainTaskStatus = EncodeChallenge.Domain.Enums.TaskStatus;

namespace EncodeChallenge.Application.Tasks.ChangeTaskStatus;

public sealed record ChangeTaskStatusCommand(Guid TaskId, DomainTaskStatus Status) : IRequest<TaskListItem>;
