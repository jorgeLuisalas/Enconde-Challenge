namespace EncodeChallenge.Domain.Entities;

public sealed class User : BaseEntity
{
    private User() { }

    private User(string name, string email, string passwordHash, Guid teamId)
    {
        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        TeamId = teamId;
    }

    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Guid TeamId { get; private set; }
    public Team Team { get; private set; } = null!;
    public ICollection<TaskItem> CreatedTasks { get; private set; } = new List<TaskItem>();

    public static User Create(string name, string email, string passwordHash, Guid teamId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es obligatorio.", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de contraseña es obligatorio.", nameof(passwordHash));

        if (teamId == Guid.Empty)
            throw new ArgumentException("El equipo es obligatorio.", nameof(teamId));

        return new User(name, email, passwordHash, teamId);
    }
}
