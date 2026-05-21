using MediatR;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Application.Contracts.Services;
using EncodeChallenge.Application.Exceptions;

namespace EncodeChallenge.Application.Tasks.DeleteTask;

public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly ITaskRepository _tasks;
    private readonly ITaskPolicyService _taskPolicy;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommandHandler(ITaskRepository tasks, ITaskPolicyService taskPolicy, IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _taskPolicy = taskPolicy;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.TaskId, cancellationToken);

        if (task is null)
            throw new NotFoundException("No se encontró la tarea solicitada.");

        _taskPolicy.EnsureCurrentUserCanDelete(task);

        _tasks.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
