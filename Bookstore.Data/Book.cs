using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookstore.Data;

[Table("Books")]
public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int PagesCount { get; set; }
    public int PublishYear { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CostPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SalePrice { get; set; }

    public int Quantity { get; set; }

    public int AuthorId { get; set; }
    [ForeignKey(nameof(AuthorId))]
    public Author Author { get; set; } = null!;

    public int PublisherId { get; set; }
    [ForeignKey(nameof(PublisherId))]
    public Publisher Publisher { get; set; } = null!;

    public int GenreId { get; set; }
    [ForeignKey(nameof(GenreId))]
    public Genre Genre { get; set; } = null!;

    public int? PreviousBookId { get; set; }
    [ForeignKey(nameof(PreviousBookId))]
    public Book? PreviousBook { get; set; }

    public ICollection<Book> Sequels { get; set; } = new List<Book>();

    public int? PromotionId { get; set; }
    [ForeignKey(nameof(PromotionId))]
    public Promotion? Promotion { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<WriteOff> WriteOffs { get; set; } = new List<WriteOff>();
    public ICollection<ReservedBook> Reservations { get; set; } = new List<ReservedBook>();

    [NotMapped]
    public decimal CurrentPrice
    {
        get
        {
            if (Promotion != null && DateTime.Now >= Promotion.StartDate && DateTime.Now <= Promotion.EndDate)
            {
                return SalePrice * (1.0m - (Promotion.DiscountPercent / 100.0m));
            }
            return SalePrice;
        }
    }
}
