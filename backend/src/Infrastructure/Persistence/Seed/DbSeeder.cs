using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Domain.Entities;
using DomainTaskStatus = EncodeChallenge.Domain.Enums.TaskStatus;
using EncodeChallenge.Persistence.Context;

namespace EncodeChallenge.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        var dbContext = serviceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = serviceProvider.GetRequiredService<IPasswordHasher>();

        if (await dbContext.Users.AnyAsync(cancellationToken))
            return;

        var team = Team.Create("Demo Team");
        var user = User.Create("Demo User", "demo@encodechallenge.local", passwordHasher.Hash("Demo123!"), team.Id);

        var task1 = TaskItem.Create("Preparar tablero del equipo", "Crear las primeras tareas compartidas.", team.Id, user.Id);
        var task2 = TaskItem.Create("Revisar flujo de estados", "Validar que las tareas avancen en una sola dirección.", team.Id, user.Id);
        task2.ChangeStatus(DomainTaskStatus.InProgress);

        await dbContext.Teams.AddAsync(team, cancellationToken);
        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.Tasks.AddRangeAsync([task1, task2], cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
