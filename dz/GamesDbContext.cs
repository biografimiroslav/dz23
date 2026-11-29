using Microsoft.EntityFrameworkCore;

namespace dz;

public class GamesDbContext : DbContext
{
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Studio> Studios => Set<Studio>();
    public DbSet<StudioBranch> StudioBranches => Set<StudioBranch>();
    public DbSet<Game> Games => Set<Game>();

    public GamesDbContext()
    {
    }

    public GamesDbContext(DbContextOptions<GamesDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=games.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Countries");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);

            entity.HasMany(c => c.Cities)
                  .WithOne(city => city.Country)
                  .HasForeignKey(city => city.CountryId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(c => c.Studios)
                  .WithOne(s => s.Country)
                  .HasForeignKey(s => s.CountryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);

            entity.HasMany(c => c.Branches)
                  .WithOne(b => b.City)
                  .HasForeignKey(b => b.CityId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Studio>(entity =>
        {
            entity.ToTable("Studios");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(150);
            entity.HasIndex(s => s.Name).IsUnique();

            entity.HasMany(s => s.Games)
                  .WithOne(g => g.Studio)
                  .HasForeignKey(g => g.StudioId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(s => s.Branches)
                  .WithOne(b => b.Studio)
                  .HasForeignKey(b => b.StudioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudioBranch>(entity =>
        {
            entity.ToTable("StudioBranches");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Address).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.ToTable("Games");
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Title).IsRequired().HasMaxLength(150);
            entity.Property(g => g.Genre).IsRequired().HasMaxLength(80);
            entity.Property(g => g.GameMode).IsRequired().HasMaxLength(50);
        });
    }
}
