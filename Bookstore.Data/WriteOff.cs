using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookstore.Data;

[Table("WriteOffs")]
public class WriteOff
{
    [Key]
    public int Id { get; set; }

    public int BookId { get; set; }
    [ForeignKey(nameof(BookId))]
    public Book Book { get; set; } = null!;

    public int Quantity { get; set; }

    [Required]
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;

    public DateTime Date { get; set; }
}
