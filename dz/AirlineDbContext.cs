using Microsoft.EntityFrameworkCore;

namespace dz;

public class AirlineDbContext : DbContext
{
    public DbSet<Airplane> Airplanes => Set<Airplane>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Account> Accounts => Set<Account>();

    public AirlineDbContext()
    {
    }

    public AirlineDbContext(DbContextOptions<AirlineDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=airline.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Model).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Type).IsRequired().HasMaxLength(50);
            entity.Property(a => a.Country).IsRequired().HasMaxLength(100);

            entity.HasMany(a => a.Flights)
                  .WithOne(f => f.Airplane)
                  .HasForeignKey(f => f.AirplaneId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Gender).IsRequired().HasMaxLength(20);

            entity.HasOne(c => c.Account)
                  .WithOne(a => a.Client)
                  .HasForeignKey<Account>(a => a.ClientId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Login).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Password).IsRequired().HasMaxLength(100);
            entity.HasIndex(a => a.Login).IsUnique();
        });

        modelBuilder.Entity<Flight>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.FlightNumber).IsRequired().HasMaxLength(20);
            entity.Property(f => f.DeparturePlace).IsRequired().HasMaxLength(150);
            entity.Property(f => f.ArrivalPlace).IsRequired().HasMaxLength(150);

            entity.HasMany(f => f.Clients)
                  .WithMany(c => c.Flights)
                  .UsingEntity(j => j.ToTable("FlightClients"));
        });
    }
}
