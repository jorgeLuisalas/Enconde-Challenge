using Microsoft.EntityFrameworkCore;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Domain.Entities;
using EncodeChallenge.Persistence.Context;

namespace EncodeChallenge.Persistence.Repositories;

public sealed class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _dbContext;

    public TaskRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<TaskItem>> GetByTeamIdAsync(Guid teamId, CancellationToken cancellationToken)
    {
        return await _dbContext.Tasks
            .AsNoTracking()
            .Include(task => task.CreatedByUser)
            .Where(task => task.TeamId == teamId)
            .OrderByDescending(task => task.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<TaskItem?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        return _dbContext.Tasks
            .Include(task => task.CreatedByUser)
            .FirstOrDefaultAsync(task => task.Id == taskId, cancellationToken);
    }

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken)
    {
        await _dbContext.Tasks.AddAsync(task, cancellationToken);
    }

    public void Remove(TaskItem task)
    {
        _dbContext.Tasks.Remove(task);
    }
}
