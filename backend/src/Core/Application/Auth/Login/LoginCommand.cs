using MediatR;

namespace EncodeChallenge.Application.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
