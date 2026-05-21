namespace EncodeChallenge.Application.Contracts.Authentication;

public interface ICurrentUser
{
    Guid UserId { get; }
    Guid TeamId { get; }
    string Email { get; }
    bool IsAuthenticated { get; }
}
