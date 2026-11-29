namespace dz;

public class Airplane
{
    public int Id { get; set; }
    public string Model { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int MaxPassengers { get; set; }
    public string Country { get; set; } = string.Empty;

    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
