namespace EncodeChallenge.Application.Auth.Login;

public sealed record LoginResponse(string Token, string Name, string Email, string TeamName);
