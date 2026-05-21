using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Application.Contracts.Authentication;

public interface ITokenGenerator
{
    string Generate(User user);
}
