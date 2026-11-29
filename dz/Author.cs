namespace dz;

public class Author
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int BirthYear { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public List<Book> Books { get; set; } = new();

    public override string ToString() => FullName;
}
