namespace dz;

public class MembershipCard
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal Price { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
}
