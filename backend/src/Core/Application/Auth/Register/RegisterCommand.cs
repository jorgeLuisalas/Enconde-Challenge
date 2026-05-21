using MediatR;

namespace EncodeChallenge.Application.Auth.Register;

public sealed record RegisterCommand(string Name, string Email, string Password, string TeamName) : IRequest<RegisterResponse>;
