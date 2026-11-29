using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookstore.Data;

[Table("ReservedBooks")]
public class ReservedBook
{
    [Key]
    public int Id { get; set; }

    public int BookId { get; set; }
    [ForeignKey(nameof(BookId))]
    public Book Book { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string CustomerPhone { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public DateTime ReservedDate { get; set; }
    public bool IsClaimed { get; set; }
}
