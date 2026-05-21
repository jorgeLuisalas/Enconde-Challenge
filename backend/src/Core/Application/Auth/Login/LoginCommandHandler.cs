using MediatR;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Application.Exceptions;

namespace EncodeChallenge.Application.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;

    public LoginCommandHandler(IUserRepository users, IPasswordHasher passwordHasher, ITokenGenerator tokenGenerator)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Email o contraseña inválidos.");

        var token = _tokenGenerator.Generate(user);
        return new LoginResponse(token, user.Name, user.Email, user.Team.Name);
    }
}
