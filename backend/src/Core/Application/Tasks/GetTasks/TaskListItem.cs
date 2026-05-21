namespace EncodeChallenge.Application.Tasks.GetTasks;

public sealed record TaskListItem(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    Guid CreatedByUserId,
    string CreatedByName,
    DateTime CreatedAtUtc,
    bool CanDelete);
