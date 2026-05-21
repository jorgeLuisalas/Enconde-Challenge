using MediatR;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Application.Tasks.GetTasks;
using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Tasks.CreateTask;

public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskListItem>
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskCommandHandler(ITaskRepository tasks, ICurrentUser currentUser, IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskListItem> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(request.Title, request.Description, _currentUser.TeamId, _currentUser.UserId);

        await _tasks.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TaskListItem(
            task.Id,
            task.Title,
            task.Description,
            task.Status.ToString(),
            task.CreatedByUserId,
            _currentUser.Email,
            task.CreatedAtUtc,
            CanDelete: true);
    }
}
