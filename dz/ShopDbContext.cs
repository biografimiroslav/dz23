using Microsoft.EntityFrameworkCore;

namespace dz;

public class ShopDbContext : DbContext
{
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Worker> Workers => Set<Worker>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    public ShopDbContext()
    {
    }

    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=shop.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shop>()
            .HasMany(s => s.Products)
            .WithMany(p => p.Shops)
            .UsingEntity(j => j.ToTable("ShopProducts"));
    }
}
