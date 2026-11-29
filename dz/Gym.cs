namespace dz;

public class Gym
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
    public ICollection<Member> Members { get; set; } = new List<Member>();
}
