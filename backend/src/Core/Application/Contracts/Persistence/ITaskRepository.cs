using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Contracts.Persistence;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetByTeamIdAsync(Guid teamId, CancellationToken cancellationToken);
    Task<TaskItem?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken);
    Task AddAsync(TaskItem task, CancellationToken cancellationToken);
    void Remove(TaskItem task);
}
