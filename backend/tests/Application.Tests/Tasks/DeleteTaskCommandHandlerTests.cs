using Xunit;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Application.Exceptions;
using EncodeChallenge.Application.Tasks.DeleteTask;
using EncodeChallenge.Application.Services;
using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Tests.Tasks;

public sealed class DeleteTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Delete_Task_When_Current_User_Is_Creator()
    {
        var teamId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("Tarea", null, teamId, userId);
        var taskRepository = new FakeTaskRepository(task);
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser(userId, teamId);
        var handler = new DeleteTaskCommandHandler(taskRepository, new TaskPolicyService(currentUser), unitOfWork);

        await handler.Handle(new DeleteTaskCommand(task.Id), CancellationToken.None);

        Assert.True(taskRepository.WasRemoved);
        Assert.Equal(1, unitOfWork.SaveChangesCalls);
    }

    [Fact]
    public async Task Handle_Should_Reject_Delete_When_Current_User_Is_Not_Creator()
    {
        var teamId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();
        var task = TaskItem.Create("Tarea", null, teamId, creatorId);
        var handler = new DeleteTaskCommandHandler(
            new FakeTaskRepository(task),
            new TaskPolicyService(new FakeCurrentUser(anotherUserId, teamId)),
            new FakeUnitOfWork());

        await Assert.ThrowsAsync<ForbiddenException>(() => handler.Handle(new DeleteTaskCommand(task.Id), CancellationToken.None));
    }

    private sealed class FakeTaskRepository : ITaskRepository
    {
        private readonly TaskItem _task;

        public FakeTaskRepository(TaskItem task)
        {
            _task = task;
        }

        public bool WasRemoved { get; private set; }

        public Task<IReadOnlyList<TaskItem>> GetByTeamIdAsync(Guid teamId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TaskItem>>([_task]);

        public Task<TaskItem?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken) =>
            Task.FromResult<TaskItem?>(_task.Id == taskId ? _task : null);

        public Task AddAsync(TaskItem task, CancellationToken cancellationToken) => Task.CompletedTask;

        public void Remove(TaskItem task)
        {
            WasRemoved = true;
        }
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCalls { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCalls++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public FakeCurrentUser(Guid userId, Guid teamId)
        {
            UserId = userId;
            TeamId = teamId;
        }

        public Guid UserId { get; }
        public Guid TeamId { get; }
        public string Email => "test@encodechallenge.local";
        public bool IsAuthenticated => true;
    }
}
