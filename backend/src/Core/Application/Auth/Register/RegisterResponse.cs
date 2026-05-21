namespace EncodeChallenge.Application.Auth.Register;

public sealed record RegisterResponse(string Token, string Name, string Email, string TeamName);
