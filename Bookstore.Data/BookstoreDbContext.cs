using Microsoft.EntityFrameworkCore;

namespace Bookstore.Data;

public class BookstoreDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<WriteOff> WriteOffs => Set<WriteOff>();
    public DbSet<ReservedBook> ReservedBooks => Set<ReservedBook>();

    public BookstoreDbContext()
    {
    }

    public BookstoreDbContext(DbContextOptions<BookstoreDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=bookstore.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasOne(b => b.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(b => b.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Publisher)
                  .WithMany(p => p.Books)
                  .HasForeignKey(b => b.PublisherId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Genre)
                  .WithMany(g => g.Books)
                  .HasForeignKey(b => b.GenreId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Promotion)
                  .WithMany(p => p.Books)
                  .HasForeignKey(b => b.PromotionId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(b => b.PreviousBook)
                  .WithMany(b => b.Sequels)
                  .HasForeignKey(b => b.PreviousBookId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasOne(s => s.Book)
                  .WithMany(b => b.Sales)
                  .HasForeignKey(s => s.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WriteOff>(entity =>
        {
            entity.HasOne(w => w.Book)
                  .WithMany(b => b.WriteOffs)
                  .HasForeignKey(w => w.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReservedBook>(entity =>
        {
            entity.HasOne(r => r.Book)
                  .WithMany(b => b.Reservations)
                  .HasForeignKey(r => r.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
