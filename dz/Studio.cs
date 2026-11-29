namespace dz;

public class Studio
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int FoundationYear { get; set; }

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public ICollection<StudioBranch> Branches { get; set; } = new List<StudioBranch>();
    public ICollection<Game> Games { get; set; } = new List<Game>();
}
