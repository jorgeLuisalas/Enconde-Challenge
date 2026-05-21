using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Contracts.Services;

public interface ITaskPolicyService
{
    void EnsureBelongsToCurrentTeam(TaskItem task);
    void EnsureCurrentUserCanDelete(TaskItem task);
}
