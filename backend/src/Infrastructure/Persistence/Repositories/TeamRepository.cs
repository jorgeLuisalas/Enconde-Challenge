using Microsoft.EntityFrameworkCore;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Domain.Entities;
using EncodeChallenge.Persistence.Context;

namespace EncodeChallenge.Persistence.Repositories;

public sealed class TeamRepository : ITeamRepository
{
    private readonly AppDbContext _dbContext;

    public TeamRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Team?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return _dbContext.Teams
            .FirstOrDefaultAsync(team => team.Name.ToLower() == normalizedName, cancellationToken);
    }

    public async Task AddAsync(Team team, CancellationToken cancellationToken)
    {
        await _dbContext.Teams.AddAsync(team, cancellationToken);
    }
}
