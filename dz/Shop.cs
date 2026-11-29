using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dz;

[Table("Shops")]
public class Shop
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Address { get; set; } = string.Empty;

    public int CityId { get; set; }

    [ForeignKey(nameof(CityId))]
    public City City { get; set; } = null!;

    public int? ParkingArea { get; set; }

    public ICollection<Worker> Workers { get; set; } = new List<Worker>();

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
