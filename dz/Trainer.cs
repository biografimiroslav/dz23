namespace dz;

public class Trainer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    public int GymId { get; set; }
    public Gym Gym { get; set; } = null!;

    public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
}
