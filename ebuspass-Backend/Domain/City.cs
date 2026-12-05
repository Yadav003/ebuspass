namespace ebuspass_Backend.Domain;

public sealed class City
{
    public int Id { get; private set; }
    public int DistrictId { get; private set; }
    public District District { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;

    private City()
    {
    }

    public City(int id, int districtId, string name)
    {
        Id = id;
        DistrictId = districtId;
        Name = name;
    }
}
