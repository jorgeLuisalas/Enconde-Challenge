using MediatR;

namespace EncodeChallenge.Application.Tasks.DeleteTask;

public sealed record DeleteTaskCommand(Guid TaskId) : IRequest;
