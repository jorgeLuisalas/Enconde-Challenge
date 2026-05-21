using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Services;
using EncodeChallenge.Application.Exceptions;
using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Services;

public sealed class TaskPolicyService : ITaskPolicyService
{
    private readonly ICurrentUser _currentUser;

    public TaskPolicyService(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public void EnsureBelongsToCurrentTeam(TaskItem task)
    {
        if (task.TeamId != _currentUser.TeamId)
            throw new NotFoundException("No se encontró la tarea solicitada.");
    }

    public void EnsureCurrentUserCanDelete(TaskItem task)
    {
        EnsureBelongsToCurrentTeam(task);

        if (task.CreatedByUserId != _currentUser.UserId)
            throw new ForbiddenException("Solo el usuario que creó la tarea puede eliminarla.");
    }
}
