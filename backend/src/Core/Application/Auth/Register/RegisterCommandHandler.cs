using MediatR;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Application.Contracts.Persistence;
using EncodeChallenge.Application.Exceptions;
using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Auth.Register;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IUserRepository _users;
    private readonly ITeamRepository _teams;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(
        IUserRepository users,
        ITeamRepository teams,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _teams = teams;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _users.ExistsByEmailAsync(email, cancellationToken))
            throw new ConflictException("Ya existe un usuario registrado con ese email.");

        var team = await _teams.GetByNameAsync(request.TeamName, cancellationToken);
        if (team is null)
        {
            team = Team.Create(request.TeamName);
            await _teams.AddAsync(team, cancellationToken);
        }

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Name, email, passwordHash, team.Id);

        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokenGenerator.Generate(user);
        return new RegisterResponse(token, user.Name, user.Email, team.Name);
    }
}
