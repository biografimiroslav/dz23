namespace dz;

public class Client
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;

    public Account? Account { get; set; }

    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
