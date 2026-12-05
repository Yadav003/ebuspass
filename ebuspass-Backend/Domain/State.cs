namespace ebuspass_Backend.Domain;

public sealed class State
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public ICollection<District> Districts { get; private set; } = new List<District>();

    private State()
    {
    }

    public State(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
