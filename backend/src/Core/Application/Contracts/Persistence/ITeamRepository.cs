using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Contracts.Persistence;

public interface ITeamRepository
{
    Task<Team?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task AddAsync(Team team, CancellationToken cancellationToken);
}
