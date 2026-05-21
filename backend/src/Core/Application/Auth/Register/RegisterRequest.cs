namespace EncodeChallenge.Application.Auth.Register;

public sealed record RegisterRequest(string Name, string Email, string Password, string TeamName);
