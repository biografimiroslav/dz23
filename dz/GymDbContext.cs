using Microsoft.EntityFrameworkCore;

namespace dz;

public class GymDbContext : DbContext
{
    public DbSet<Gym> Gyms => Set<Gym>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipCard> MembershipCards => Set<MembershipCard>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();

    public GymDbContext()
    {
    }

    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=gym.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Gym>(entity =>
        {
            entity.ToTable("Gyms");
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(g => g.Address)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(g => g.Phone)
                  .IsRequired()
                  .HasMaxLength(30);

            entity.HasMany(g => g.Trainers)
                  .WithOne(t => t.Gym)
                  .HasForeignKey(t => t.GymId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(g => g.Members)
                  .WithMany(m => m.Gyms)
                  .UsingEntity(j => j.ToTable("GymMembers"));

            entity.HasData(
                new Gym { Id = 1, Name = "GymFit Centre", Address = "вул. Хрещатик, 15, Київ", Phone = "+380441234567" },
                new Gym { Id = 2, Name = "PowerGym Arena", Address = "просп. Перемоги, 32, Київ", Phone = "+380447654321" },
                new Gym { Id = 3, Name = "Titan Iron Club", Address = "вул. Стрийська, 45, Львів", Phone = "+380322233445" }
            );
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.ToTable("Trainers");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.FirstName)
                  .IsRequired()
                  .HasMaxLength(60);

            entity.Property(t => t.LastName)
                  .IsRequired()
                  .HasMaxLength(60);

            entity.Property(t => t.Specialization)
                  .IsRequired()
                  .HasMaxLength(80);

            entity.Property(t => t.Salary)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.HasMany(t => t.Sessions)
                  .WithOne(s => s.Trainer)
                  .HasForeignKey(s => s.TrainerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new { Id = 1, FirstName = "Андрій", LastName = "Бойко", Specialization = "Бодібілдинг / Паверліфтинг", Salary = 30000m, GymId = 1 },
                new { Id = 2, FirstName = "Оксана", LastName = "Кравчук", Specialization = "Кросфіт / Стретчинг", Salary = 26000m, GymId = 1 },
                new { Id = 3, FirstName = "Максим", LastName = "Дмитренко", Specialization = "Функціональний тренінг", Salary = 28000m, GymId = 2 },
                new { Id = 4, FirstName = "Юрій", LastName = "Савченко", Specialization = "Важка атлетика", Salary = 32000m, GymId = 3 }
            );
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("Members");
            entity.HasKey(m => m.Id);

            entity.Property(m => m.FirstName)
                  .IsRequired()
                  .HasMaxLength(60);

            entity.Property(m => m.LastName)
                  .IsRequired()
                  .HasMaxLength(60);

            entity.Property(m => m.Email)
                  .IsRequired()
                  .HasMaxLength(120);

            entity.HasIndex(m => m.Email)
                  .IsUnique();

            entity.Property(m => m.Phone)
                  .IsRequired()
                  .HasMaxLength(30);

            entity.HasOne(m => m.MembershipCard)
                  .WithOne(c => c.Member)
                  .HasForeignKey<MembershipCard>(c => c.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(m => m.Sessions)
                  .WithOne(s => s.Member)
                  .HasForeignKey(s => s.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new Member { Id = 1, FirstName = "Іван", LastName = "Петренко", Email = "ivan.p@gmail.com", Phone = "+380501112233" },
                new Member { Id = 2, FirstName = "Наталія", LastName = "Сидоренко", Email = "natali.s@ukr.net", Phone = "+380674445566" },
                new Member { Id = 3, FirstName = "Василь", LastName = "Мороз", Email = "v.moroz@meta.ua", Phone = "+380937778899" }
            );
        });

        modelBuilder.Entity<MembershipCard>(entity =>
        {
            entity.ToTable("MembershipCards");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.CardNumber)
                  .IsRequired()
                  .HasMaxLength(40);

            entity.HasIndex(c => c.CardNumber)
                  .IsUnique();

            entity.Property(c => c.Type)
                  .IsRequired()
                  .HasMaxLength(30);

            entity.Property(c => c.Price)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.HasData(
                new { Id = 1, CardNumber = "CARD-GOLD-001", Type = "Gold", IssueDate = new DateTime(2026, 1, 10), ExpiryDate = new DateTime(2027, 1, 10), Price = 12000m, MemberId = 1 },
                new { Id = 2, CardNumber = "CARD-VIP-002", Type = "VIP", IssueDate = new DateTime(2026, 2, 1), ExpiryDate = new DateTime(2027, 2, 1), Price = 18000m, MemberId = 2 },
                new { Id = 3, CardNumber = "CARD-STD-003", Type = "Standard", IssueDate = new DateTime(2026, 3, 15), ExpiryDate = new DateTime(2026, 9, 15), Price = 6500m, MemberId = 3 }
            );
        });

        modelBuilder.Entity<TrainingSession>(entity =>
        {
            entity.ToTable("TrainingSessions");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Title)
                  .IsRequired()
                  .HasMaxLength(120);

            entity.Property(s => s.Price)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.Property(s => s.DurationMinutes)
                  .HasDefaultValue(60);

            entity.HasData(
                new { Id = 1, Title = "Персональне тренування зі штангою", DateTime = new DateTime(2026, 11, 30, 10, 0, 0), DurationMinutes = 60, Price = 500m, TrainerId = 1, MemberId = 1 },
                new { Id = 2, Title = "Індивідуальний стретчинг та рекавері", DateTime = new DateTime(2026, 11, 30, 12, 0, 0), DurationMinutes = 45, Price = 450m, TrainerId = 2, MemberId = 2 },
                new { Id = 3, Title = "Функціональний крос-тренінг", DateTime = new DateTime(2026, 12, 1, 17, 30, 0), DurationMinutes = 90, Price = 600m, TrainerId = 3, MemberId = 3 },
                new { Id = 4, Title = "Інтенсивне силове тренування", DateTime = new DateTime(2026, 12, 2, 15, 0, 0), DurationMinutes = 60, Price = 500m, TrainerId = 1, MemberId = 3 }
            );
        });
    }
}
