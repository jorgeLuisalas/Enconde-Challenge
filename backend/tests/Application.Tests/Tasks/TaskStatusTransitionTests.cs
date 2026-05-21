using Xunit;
using EncodeChallenge.Domain.Entities;
using EncodeChallenge.Domain.Exceptions;
using DomainTaskStatus = EncodeChallenge.Domain.Enums.TaskStatus;

namespace EncodeChallenge.Application.Tests.Tasks;

public sealed class TaskStatusTransitionTests
{
    [Fact]
    public void ChangeStatus_Should_Advance_From_Pending_To_InProgress()
    {
        var task = TaskItem.Create("Tarea", null, Guid.NewGuid(), Guid.NewGuid());

        task.ChangeStatus(DomainTaskStatus.InProgress);

        Assert.Equal(DomainTaskStatus.InProgress, task.Status);
    }

    [Fact]
    public void ChangeStatus_Should_Advance_From_InProgress_To_Done()
    {
        var task = TaskItem.Create("Tarea", null, Guid.NewGuid(), Guid.NewGuid());
        task.ChangeStatus(DomainTaskStatus.InProgress);

        task.ChangeStatus(DomainTaskStatus.Done);

        Assert.Equal(DomainTaskStatus.Done, task.Status);
    }

    [Fact]
    public void ChangeStatus_Should_Reject_Backwards_Transition()
    {
        var task = TaskItem.Create("Tarea", null, Guid.NewGuid(), Guid.NewGuid());
        task.ChangeStatus(DomainTaskStatus.InProgress);

        Assert.Throws<InvalidTaskStatusTransitionException>(() => task.ChangeStatus(DomainTaskStatus.Pending));
    }
}
