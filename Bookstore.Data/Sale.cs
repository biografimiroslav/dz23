using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookstore.Data;

[Table("Sales")]
public class Sale
{
    [Key]
    public int Id { get; set; }

    public int BookId { get; set; }
    [ForeignKey(nameof(BookId))]
    public Book Book { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    public DateTime SaleDate { get; set; }
}
