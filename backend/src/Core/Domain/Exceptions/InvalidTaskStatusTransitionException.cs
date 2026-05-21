using DomainTaskStatus = EncodeChallenge.Domain.Enums.TaskStatus;

namespace EncodeChallenge.Domain.Exceptions;

public sealed class InvalidTaskStatusTransitionException : DomainException
{
    public InvalidTaskStatusTransitionException(DomainTaskStatus currentStatus, DomainTaskStatus requestedStatus)
        : base($"No se puede cambiar una tarea de {currentStatus} a {requestedStatus}. La transición válida es Pending -> InProgress -> Done.")
    {
    }
}
