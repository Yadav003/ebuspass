namespace ebuspass_Backend.Domain;

public sealed class District
{
    public int Id { get; private set; }
    public int StateId { get; private set; }
    public State State { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public ICollection<City> Cities { get; private set; } = new List<City>();

    private District()
    {
    }

    public District(int id, int stateId, string name)
    {
        Id = id;
        StateId = stateId;
        Name = name;
    }
}
