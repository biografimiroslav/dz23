namespace dz;

public class Member
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public MembershipCard? MembershipCard { get; set; }

    public ICollection<Gym> Gyms { get; set; } = new List<Gym>();
    public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
}
