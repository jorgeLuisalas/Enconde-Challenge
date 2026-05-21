namespace EncodeChallenge.Domain.Entities;

public sealed class Team : BaseEntity
{
    private Team() { }

    private Team(string name)
    {
        Name = name.Trim();
    }

    public string Name { get; private set; } = string.Empty;
    public ICollection<User> Users { get; private set; } = new List<User>();
    public ICollection<TaskItem> Tasks { get; private set; } = new List<TaskItem>();

    public static Team Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del equipo es obligatorio.", nameof(name));

        return new Team(name);
    }
}
