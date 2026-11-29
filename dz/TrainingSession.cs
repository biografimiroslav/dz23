namespace dz;

public class TrainingSession
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }

    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
}
