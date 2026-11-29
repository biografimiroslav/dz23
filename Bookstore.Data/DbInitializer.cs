using Microsoft.EntityFrameworkCore;

namespace Bookstore.Data;

public static class DbInitializer
{
    public static void Initialize(BookstoreDbContext context)
    {
        context.Database.Migrate();

        if (context.Users.Any())
        {
            return;
        }

        var admin = new User
        {
            Username = "admin",
            Password = "admin123",
            FullName = "Адміністратор Магазину",
            Role = "Admin"
        };

        var cashier = new User
        {
            Username = "cashier",
            Password = "cashier123",
            FullName = "Касир Олена",
            Role = "Cashier"
        };

        context.Users.AddRange(admin, cashier);
        context.SaveChanges();

        var author1 = new Author { FullName = "Анджей Сапковський" };
        var author2 = new Author { FullName = "Джордж Орвелл" };
        var author3 = new Author { FullName = "Стівен Кінг" };
        var author4 = new Author { FullName = "Сергій Жадан" };
        context.Authors.AddRange(author1, author2, author3, author4);
        context.SaveChanges();

        var pub1 = new Publisher { Name = "Клуб Сімейного Дозвілля (КСД)" };
        var pub2 = new Publisher { Name = "А-БА-БА-ГА-ЛА-МА-ГА" };
        var pub3 = new Publisher { Name = "Наш Формат" };
        context.Publishers.AddRange(pub1, pub2, pub3);
        context.SaveChanges();

        var genre1 = new Genre { Name = "Фентезі" };
        var genre2 = new Genre { Name = "Антиутопія" };
        var genre3 = new Genre { Name = "Жахи / Трилер" };
        var genre4 = new Genre { Name = "Сучасна проза" };
        context.Genres.AddRange(genre1, genre2, genre3, genre4);
        context.SaveChanges();

        var promo1 = new Promotion
        {
            Name = "Тиждень новорічної тематики",
            DiscountPercent = 10.0m,
            StartDate = DateTime.Now.AddDays(-5),
            EndDate = DateTime.Now.AddDays(15)
        };

        var promo2 = new Promotion
        {
            Name = "Зимовий фантастичний розпродаж",
            DiscountPercent = 15.0m,
            StartDate = DateTime.Now.AddDays(-2),
            EndDate = DateTime.Now.AddDays(20)
        };

        context.Promotions.AddRange(promo1, promo2);
        context.SaveChanges();

        var b1 = new Book
        {
            Title = "Відьмак. Останнє бажання (Книга 1)",
            Author = author1,
            Publisher = pub1,
            Genre = genre1,
            PagesCount = 384,
            PublishYear = 2022,
            CostPrice = 200.0m,
            SalePrice = 350.0m,
            Quantity = 25,
            Promotion = promo2
        };
        context.Books.Add(b1);
        context.SaveChanges();

        var b2 = new Book
        {
            Title = "Відьмак. Меч призначення (Книга 2)",
            Author = author1,
            Publisher = pub1,
            Genre = genre1,
            PagesCount = 416,
            PublishYear = 2023,
            CostPrice = 220.0m,
            SalePrice = 370.0m,
            Quantity = 18,
            PreviousBook = b1,
            Promotion = promo2
        };

        var b3 = new Book
        {
            Title = "1984",
            Author = author2,
            Publisher = pub3,
            Genre = genre2,
            PagesCount = 320,
            PublishYear = 2021,
            CostPrice = 150.0m,
            SalePrice = 280.0m,
            Quantity = 30,
            Promotion = promo1
        };

        var b4 = new Book
        {
            Title = "Сяйво",
            Author = author3,
            Publisher = pub1,
            Genre = genre3,
            PagesCount = 640,
            PublishYear = 2022,
            CostPrice = 250.0m,
            SalePrice = 420.0m,
            Quantity = 15
        };

        var b5 = new Book
        {
            Title = "Інтернат",
            Author = author4,
            Publisher = pub2,
            Genre = genre4,
            PagesCount = 336,
            PublishYear = 2024,
            CostPrice = 180.0m,
            SalePrice = 320.0m,
            Quantity = 20
        };

        context.Books.AddRange(b2, b3, b4, b5);
        context.SaveChanges();

        var now = DateTime.Now;
        var s1 = new Sale { Book = b1, Quantity = 3, UnitPrice = b1.CurrentPrice, TotalAmount = b1.CurrentPrice * 3, SaleDate = now };
        var s2 = new Sale { Book = b3, Quantity = 2, UnitPrice = b3.CurrentPrice, TotalAmount = b3.CurrentPrice * 2, SaleDate = now.AddHours(-3) };
        var s3 = new Sale { Book = b2, Quantity = 4, UnitPrice = b2.CurrentPrice, TotalAmount = b2.CurrentPrice * 4, SaleDate = now.AddDays(-2) };
        var s4 = new Sale { Book = b1, Quantity = 5, UnitPrice = b1.CurrentPrice, TotalAmount = b1.CurrentPrice * 5, SaleDate = now.AddDays(-5) };
        var s5 = new Sale { Book = b4, Quantity = 2, UnitPrice = b4.SalePrice, TotalAmount = b4.SalePrice * 2, SaleDate = now.AddDays(-14) };
        var s6 = new Sale { Book = b5, Quantity = 6, UnitPrice = b5.SalePrice, TotalAmount = b5.SalePrice * 6, SaleDate = now.AddDays(-25) };
        var s7 = new Sale { Book = b3, Quantity = 8, UnitPrice = b3.SalePrice, TotalAmount = b3.SalePrice * 8, SaleDate = now.AddDays(-50) };

        context.Sales.AddRange(s1, s2, s3, s4, s5, s6, s7);
        context.SaveChanges();

        var res1 = new ReservedBook
        {
            Book = b2,
            CustomerName = "Олександр Коваленко",
            CustomerPhone = "+380509998877",
            Quantity = 1,
            ReservedDate = now.AddDays(-1),
            IsClaimed = false
        };
        context.ReservedBooks.Add(res1);
        context.SaveChanges();
    }
}
