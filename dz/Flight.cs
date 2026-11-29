namespace dz;

public class Flight
{
    public int Id { get; set; }
    public string FlightNumber { get; set; } = string.Empty;

    public int AirplaneId { get; set; }
    public Airplane Airplane { get; set; } = null!;

    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }

    public string DeparturePlace { get; set; } = string.Empty;
    public string ArrivalPlace { get; set; } = string.Empty;

    public ICollection<Client> Clients { get; set; } = new List<Client>();
}
