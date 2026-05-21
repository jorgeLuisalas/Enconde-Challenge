using DomainTaskStatus = EncodeChallenge.Domain.Enums.TaskStatus;
using EncodeChallenge.Domain.Exceptions;

namespace EncodeChallenge.Domain.Entities;

public sealed class TaskItem : BaseEntity
{
    private TaskItem() { }

    private TaskItem(string title, string? description, Guid teamId, Guid createdByUserId)
    {
        Title = title.Trim();
        Description = description?.Trim();
        TeamId = teamId;
        CreatedByUserId = createdByUserId;
        Status = DomainTaskStatus.Pending;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DomainTaskStatus Status { get; private set; }
    public Guid TeamId { get; private set; }
    public Team Team { get; private set; } = null!;
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;

    public static TaskItem Create(string title, string? description, Guid teamId, Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título de la tarea es obligatorio.", nameof(title));

        if (teamId == Guid.Empty)
            throw new ArgumentException("El equipo es obligatorio.", nameof(teamId));

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("El usuario creador es obligatorio.", nameof(createdByUserId));

        return new TaskItem(title, description, teamId, createdByUserId);
    }

    public void ChangeStatus(DomainTaskStatus newStatus)
    {
        if (Status == DomainTaskStatus.Pending && newStatus == DomainTaskStatus.InProgress)
        {
            Status = newStatus;
            MarkAsUpdated();
            return;
        }

        if (Status == DomainTaskStatus.InProgress && newStatus == DomainTaskStatus.Done)
        {
            Status = newStatus;
            MarkAsUpdated();
            return;
        }

        throw new InvalidTaskStatusTransitionException(Status, newStatus);
    }
}
