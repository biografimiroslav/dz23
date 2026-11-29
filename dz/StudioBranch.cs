namespace dz;

public class StudioBranch
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;

    public int StudioId { get; set; }
    public Studio Studio { get; set; } = null!;

    public int CityId { get; set; }
    public City City { get; set; } = null!;
}
