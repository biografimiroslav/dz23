using System.Text;
using Microsoft.EntityFrameworkCore;
using Bookstore.Data;

namespace dz;

internal class Program
{
    private static User? _currentUser;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        using var db = new BookstoreDbContext();
        DbInitializer.Initialize(db);

        if (!Login(db))
        {
            Console.WriteLine("Не вдалося увійти в систему. Роботу завершено.");
            return;
        }

        bool running = true;
        while (running)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine($"      ІНФОРМАЦІЙНА СИСТЕМА «КНИГАРНЯ» | Користувач: {_currentUser!.FullName}");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1.  Каталог книг (асортимент, залишки, акційні ціни)");
            Console.WriteLine("2.  Пошук книг (за назвою, автором або жанром)");
            Console.WriteLine("3.  Додати нову книгу");
            Console.WriteLine("4.  Редагувати параметри книги");
            Console.WriteLine("5.  Видалити книгу");
            Console.WriteLine("6.  Продати книгу (оформлення продажу)");
            Console.WriteLine("7.  Списати книгу (брак, пошкодження тощо)");
            Console.WriteLine("8.  Внести книгу в акцію / керування акціями");
            Console.WriteLine("9.  Відкласти книгу для покупця");
            Console.WriteLine("10. Переглянути відкладені книги");
            Console.WriteLine("11. Список новинок");
            Console.WriteLine("12. Статистика популярності (книги, автори, жанри)");
            Console.WriteLine("0.  Вихід");
            Console.WriteLine("==========================================================");
            Console.Write("Оберіть дію: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowAllBooks(db);
                    break;
                case "2":
                    SearchBooks(db);
                    break;
                case "3":
                    AddNewBook(db);
                    break;
                case "4":
                    EditBook(db);
                    break;
                case "5":
                    DeleteBook(db);
                    break;
                case "6":
                    SellBook(db);
                    break;
                case "7":
                    WriteOffBook(db);
                    break;
                case "8":
                    ManagePromotions(db);
                    break;
                case "9":
                    ReserveBook(db);
                    break;
                case "10":
                    ShowReservedBooks(db);
                    break;
                case "11":
                    ShowNewArrivals(db);
                    break;
                case "12":
                    ShowPopularityStatistics(db);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Завершення роботи. До побачення!");
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nНатисніть Enter для повернення в меню...");
                Console.ReadLine();
                try { Console.Clear(); } catch { }
            }
        }
    }

    private static bool Login(BookstoreDbContext db)
    {
        Console.WriteLine("==========================================================");
        Console.WriteLine("                   АВТОРИЗАЦІЯ В СИСТЕМІ                  ");
        Console.WriteLine("==========================================================");
        Console.WriteLine("Тестові акаунти: admin / admin123 або cashier / cashier123");
        Console.WriteLine("----------------------------------------------------------");

        for (int attempts = 3; attempts > 0; attempts--)
        {
            Console.Write("Логін: ");
            string username = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Пароль: ");
            string password = Console.ReadLine()?.Trim() ?? "";

            var user = db.Users.FirstOrDefault(u => u.Username.ToLower() == username.ToLower() && u.Password == password);
            if (user != null)
            {
                _currentUser = user;
                Console.WriteLine($"\nУспішний вхід! Вітаємо, {user.FullName} ({user.Role})!\n");
                try { Console.Clear(); } catch { }
                return true;
            }

            Console.WriteLine($"\nНевірний логін або пароль. Залишилось спроб: {attempts - 1}\n");
        }

        return false;
    }

    private static void ShowAllBooks(BookstoreDbContext db)
    {
        Console.WriteLine("--- Поточний асортимент книг у книгарні ---");
        var books = db.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.Genre)
            .Include(b => b.PreviousBook)
            .Include(b => b.Promotion)
            .OrderBy(b => b.Id)
            .ToList();

        if (books.Count == 0)
        {
            Console.WriteLine("Каталог книг порожній.");
            return;
        }

        foreach (var b in books)
        {
            PrintBookDetails(b);
        }
    }

    private static void PrintBookDetails(Book b)
    {
        string sequelInfo = b.PreviousBook != null ? $"Частина-продовження до: \"{b.PreviousBook.Title}\"" : "Окреме видання / 1-ша частина";
        string promoInfo = b.Promotion != null ? $"В акції: \"{b.Promotion.Name}\" (-{b.Promotion.DiscountPercent}%)" : "Без акції";
        decimal price = b.CurrentPrice;
        string priceInfo = b.Promotion != null ? $"{price:N2} грн (Стара ціна: {b.SalePrice:N2} грн)" : $"{b.SalePrice:N2} грн";

        Console.WriteLine($"ID [{b.Id}] \"{b.Title}\" ({b.PublishYear} р.)");
        Console.WriteLine($"  Автор:         {b.Author.FullName}");
        Console.WriteLine($"  Видавництво:   {b.Publisher.Name}");
        Console.WriteLine($"  Жанр:          {b.Genre.Name}");
        Console.WriteLine($"  Сторінок:      {b.PagesCount}");
        Console.WriteLine($"  Собівартість:  {b.CostPrice:N2} грн");
        Console.WriteLine($"  Ціна продажу:  {priceInfo}");
        Console.WriteLine($"  В наявності:   {b.Quantity} прим.");
        Console.WriteLine($"  Статус серії:  {sequelInfo}");
        Console.WriteLine($"  Акція:         {promoInfo}");
        Console.WriteLine(new string('-', 60));
    }

    private static void SearchBooks(BookstoreDbContext db)
    {
        Console.WriteLine("--- Пошук книг ---");
        Console.WriteLine("1. Пошук за назвою");
        Console.WriteLine("2. Пошук за автором");
        Console.WriteLine("3. Пошук за жанром");
        Console.Write("Оберіть критерій пошуку: ");
        string subChoice = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть пошуковий запит: ");
        string query = Console.ReadLine()?.Trim().ToLower() ?? "";

        if (string.IsNullOrWhiteSpace(query))
        {
            Console.WriteLine("Пошуковий запит не може бути порожнім.");
            return;
        }

        var q = db.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.Genre)
            .Include(b => b.PreviousBook)
            .Include(b => b.Promotion)
            .AsQueryable();

        List<Book> results = subChoice switch
        {
            "1" => q.Where(b => b.Title.ToLower().Contains(query)).ToList(),
            "2" => q.Where(b => b.Author.FullName.ToLower().Contains(query)).ToList(),
            "3" => q.Where(b => b.Genre.Name.ToLower().Contains(query)).ToList(),
            _ => new List<Book>()
        };

        Console.WriteLine($"\nЗнайдено книг: {results.Count}\n");
        foreach (var b in results)
        {
            PrintBookDetails(b);
        }
    }

    private static void AddNewBook(BookstoreDbContext db)
    {
        Console.WriteLine("--- Додавання нової книги ---");
        Console.Write("Назва книги: ");
        string title = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Помилка: назва книги є обов'язковою!");
            return;
        }

        var author = GetOrCreateAuthor(db);
        var publisher = GetOrCreatePublisher(db);
        var genre = GetOrCreateGenre(db);

        Console.Write("Кількість сторінок: ");
        int pages = int.TryParse(Console.ReadLine(), out int p) ? p : 200;

        Console.Write("Рік видання: ");
        int year = int.TryParse(Console.ReadLine(), out int y) ? y : DateTime.Now.Year;

        Console.Write("Собівартість (грн): ");
        decimal cost = decimal.TryParse(Console.ReadLine(), out decimal c) ? c : 150m;

        Console.Write("Ціна продажу (грн): ");
        decimal price = decimal.TryParse(Console.ReadLine(), out decimal pr) ? pr : 250m;

        Console.Write("Кількість примірників: ");
        int qty = int.TryParse(Console.ReadLine(), out int q) ? q : 10;

        Console.Write("Чи є ця книга продовженням іншої книги? (т/н): ");
        string isSequel = Console.ReadLine()?.Trim().ToLower() ?? "";
        int? previousBookId = null;

        if (isSequel == "т" || isSequel == "так" || isSequel == "y")
        {
            var existingBooks = db.Books.ToList();
            Console.WriteLine("Оберіть книгу, продовженням якої вона є:");
            foreach (var eb in existingBooks)
            {
                Console.WriteLine($"[{eb.Id}] {eb.Title}");
            }
            Console.Write("Введіть ID попередньої книги: ");
            if (int.TryParse(Console.ReadLine(), out int pId) && existingBooks.Any(b => b.Id == pId))
            {
                previousBookId = pId;
            }
        }

        var book = new Book
        {
            Title = title,
            AuthorId = author.Id,
            PublisherId = publisher.Id,
            GenreId = genre.Id,
            PagesCount = pages,
            PublishYear = year,
            CostPrice = cost,
            SalePrice = price,
            Quantity = qty,
            PreviousBookId = previousBookId
        };

        db.Books.Add(book);
        db.SaveChanges();

        Console.WriteLine($"\nКнигу \"{title}\" успішно додано до асортименту (ID #{book.Id})!");
    }

    private static Author GetOrCreateAuthor(BookstoreDbContext db)
    {
        var authors = db.Authors.ToList();
        Console.WriteLine("\nОберіть автора:");
        foreach (var a in authors)
        {
            Console.WriteLine($"[{a.Id}] {a.FullName}");
        }
        Console.Write("Введіть ID автора або 0 для створення нового: ");
        if (int.TryParse(Console.ReadLine(), out int aid) && authors.FirstOrDefault(a => a.Id == aid) is Author existing)
        {
            return existing;
        }

        Console.Write("Введіть ПІБ нового автора: ");
        string name = Console.ReadLine()?.Trim() ?? "Невідомий автор";
        var author = new Author { FullName = name };
        db.Authors.Add(author);
        db.SaveChanges();
        return author;
    }

    private static Publisher GetOrCreatePublisher(BookstoreDbContext db)
    {
        var pubs = db.Publishers.ToList();
        Console.WriteLine("\nОберіть видавництво:");
        foreach (var p in pubs)
        {
            Console.WriteLine($"[{p.Id}] {p.Name}");
        }
        Console.Write("Введіть ID видавництва або 0 для нового: ");
        if (int.TryParse(Console.ReadLine(), out int pid) && pubs.FirstOrDefault(p => p.Id == pid) is Publisher existing)
        {
            return existing;
        }

        Console.Write("Введіть назву нового видавництва: ");
        string name = Console.ReadLine()?.Trim() ?? "Самовидав";
        var pub = new Publisher { Name = name };
        db.Publishers.Add(pub);
        db.SaveChanges();
        return pub;
    }

    private static Genre GetOrCreateGenre(BookstoreDbContext db)
    {
        var genres = db.Genres.ToList();
        Console.WriteLine("\nОберіть жанр:");
        foreach (var g in genres)
        {
            Console.WriteLine($"[{g.Id}] {g.Name}");
        }
        Console.Write("Введіть ID жанру або 0 для нового: ");
        if (int.TryParse(Console.ReadLine(), out int gid) && genres.FirstOrDefault(g => g.Id == gid) is Genre existing)
        {
            return existing;
        }

        Console.Write("Введіть назву нового жанру: ");
        string name = Console.ReadLine()?.Trim() ?? "Різне";
        var genre = new Genre { Name = name };
        db.Genres.Add(genre);
        db.SaveChanges();
        return genre;
    }

    private static void EditBook(BookstoreDbContext db)
    {
        Console.WriteLine("--- Редагування книги ---");
        var book = SelectBook(db);
        if (book == null) return;

        Console.WriteLine($"Редагування: \"{book.Title}\". Натисніть Enter, щоб залишити без змін.");

        Console.Write($"Нова назва [{book.Title}]: ");
        string title = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(title)) book.Title = title;

        Console.Write($"Кількість сторінок [{book.PagesCount}]: ");
        string pagesStr = Console.ReadLine()?.Trim() ?? "";
        if (int.TryParse(pagesStr, out int p)) book.PagesCount = p;

        Console.Write($"Рік видання [{book.PublishYear}]: ");
        string yearStr = Console.ReadLine()?.Trim() ?? "";
        if (int.TryParse(yearStr, out int y)) book.PublishYear = y;

        Console.Write($"Собівартість [{book.CostPrice}]: ");
        string costStr = Console.ReadLine()?.Trim() ?? "";
        if (decimal.TryParse(costStr, out decimal c)) book.CostPrice = c;

        Console.Write($"Ціна продажу [{book.SalePrice}]: ");
        string priceStr = Console.ReadLine()?.Trim() ?? "";
        if (decimal.TryParse(priceStr, out decimal pr)) book.SalePrice = pr;

        Console.Write($"Кількість на складі [{book.Quantity}]: ");
        string qtyStr = Console.ReadLine()?.Trim() ?? "";
        if (int.TryParse(qtyStr, out int q)) book.Quantity = q;

        db.SaveChanges();
        Console.WriteLine($"\nДані книги \"{book.Title}\" успішно оновлено!");
    }

    private static void DeleteBook(BookstoreDbContext db)
    {
        Console.WriteLine("--- Видалення книги ---");
        var book = SelectBook(db);
        if (book == null) return;

        Console.Write($"Ви дійсно бажаєте видалити книгу \"{book.Title}\"? (т/н): ");
        string ans = Console.ReadLine()?.Trim().ToLower() ?? "";
        if (ans == "т" || ans == "так" || ans == "y")
        {
            db.Books.Remove(book);
            db.SaveChanges();
            Console.WriteLine($"\nКнигу \"{book.Title}\" успішно видалено!");
        }
        else
        {
            Console.WriteLine("Видалення скасовано.");
        }
    }

    private static void SellBook(BookstoreDbContext db)
    {
        Console.WriteLine("--- Продаж книги ---");
        var book = SelectBook(db);
        if (book == null) return;

        if (book.Quantity <= 0)
        {
            Console.WriteLine("На жаль, даної книги немає в наявності на складі.");
            return;
        }

        decimal actualUnitPrice = book.CurrentPrice;
        Console.WriteLine($"Доступно на складі: {book.Quantity} прим. Поточна ціна: {actualUnitPrice:N2} грн");
        Console.Write("Введіть кількість для продажу: ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Некоректна кількість.");
            return;
        }

        if (count > book.Quantity)
        {
            Console.WriteLine($"Неможливо продати {count} примірників. В наявності лише {book.Quantity}.");
            return;
        }

        decimal total = actualUnitPrice * count;
        book.Quantity -= count;

        var sale = new Sale
        {
            BookId = book.Id,
            Quantity = count,
            UnitPrice = actualUnitPrice,
            TotalAmount = total,
            SaleDate = DateTime.Now
        };

        db.Sales.Add(sale);
        db.SaveChanges();

        Console.WriteLine($"\nУспішно продано {count} прим. книги \"{book.Title}\" на суму {total:N2} грн!");
    }

    private static void WriteOffBook(BookstoreDbContext db)
    {
        Console.WriteLine("--- Списання книг ---");
        var book = SelectBook(db);
        if (book == null) return;

        if (book.Quantity <= 0)
        {
            Console.WriteLine("На складі немає примірників цієї книги для списання.");
            return;
        }

        Console.WriteLine($"Доступно на складі: {book.Quantity} прим.");
        Console.Write("Введіть кількість для списання: ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0 || count > book.Quantity)
        {
            Console.WriteLine("Некоректна кількість.");
            return;
        }

        Console.Write("Вкажіть причину списання (наприклад: виробничий брак, пошкодження): ");
        string reason = Console.ReadLine()?.Trim() ?? "Пошкодження";

        book.Quantity -= count;
        var writeOff = new WriteOff
        {
            BookId = book.Id,
            Quantity = count,
            Reason = reason,
            Date = DateTime.Now
        };

        db.WriteOffs.Add(writeOff);
        db.SaveChanges();

        Console.WriteLine($"\nУспішно списано {count} прим. книги \"{book.Title}\". Причина: {reason}.");
    }

    private static void ManagePromotions(BookstoreDbContext db)
    {
        Console.WriteLine("--- Внесення книг в акції / Керування акціями ---");
        Console.WriteLine("1. Переглянути активні акції");
        Console.WriteLine("2. Створити нову акцію");
        Console.WriteLine("3. Додати книгу до акції");
        Console.WriteLine("4. Вилучити книгу з акції");
        Console.Write("Оберіть дію: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        if (opt == "1")
        {
            var promos = db.Promotions.Include(p => p.Books).ToList();
            foreach (var p in promos)
            {
                Console.WriteLine($"Акція #{p.Id}: \"{p.Name}\" (Знижка: {p.DiscountPercent}%)");
                Console.WriteLine($"  Діє з {p.StartDate:yyyy-MM-dd} по {p.EndDate:yyyy-MM-dd}");
                Console.WriteLine($"  Книг в акції: {p.Books.Count}");
                foreach (var bk in p.Books)
                {
                    Console.WriteLine($"    • \"{bk.Title}\"");
                }
                Console.WriteLine(new string('-', 55));
            }
        }
        else if (opt == "2")
        {
            Console.Write("Назва нової акції: ");
            string name = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Відсоток знижки (%): ");
            decimal discount = decimal.TryParse(Console.ReadLine(), out decimal d) ? d : 10m;
            Console.Write("Тривалість акції в днях: ");
            int days = int.TryParse(Console.ReadLine(), out int dy) ? dy : 14;

            var promo = new Promotion
            {
                Name = name,
                DiscountPercent = discount,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(days)
            };
            db.Promotions.Add(promo);
            db.SaveChanges();
            Console.WriteLine($"\nАкцію \"{name}\" створено з ID #{promo.Id}!");
        }
        else if (opt == "3")
        {
            var book = SelectBook(db);
            if (book == null) return;

            var promos = db.Promotions.ToList();
            Console.WriteLine("Оберіть акцію:");
            foreach (var p in promos)
            {
                Console.WriteLine($"[{p.Id}] {p.Name} (-{p.DiscountPercent}%)");
            }
            Console.Write("Введіть ID акції: ");
            if (int.TryParse(Console.ReadLine(), out int pId) && promos.Any(p => p.Id == pId))
            {
                book.PromotionId = pId;
                db.SaveChanges();
                Console.WriteLine($"\nКнигу \"{book.Title}\" успішно додано до акції!");
            }
        }
        else if (opt == "4")
        {
            var book = SelectBook(db);
            if (book == null) return;

            book.PromotionId = null;
            db.SaveChanges();
            Console.WriteLine($"\nКнигу \"{book.Title}\" вилучено з акції.");
        }
    }

    private static void ReserveBook(BookstoreDbContext db)
    {
        Console.WriteLine("--- Відкласти книгу для покупця ---");
        var book = SelectBook(db);
        if (book == null) return;

        if (book.Quantity <= 0)
        {
            Console.WriteLine("Немає вільних примірників на складі.");
            return;
        }

        Console.Write("Ім'я покупця: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Телефон покупця: ");
        string phone = Console.ReadLine()?.Trim() ?? "";

        Console.Write($"Кількість примірників (в наявності {book.Quantity}): ");
        int count = int.TryParse(Console.ReadLine(), out int cnt) && cnt > 0 && cnt <= book.Quantity ? cnt : 1;

        book.Quantity -= count;
        var res = new ReservedBook
        {
            BookId = book.Id,
            CustomerName = name,
            CustomerPhone = phone,
            Quantity = count,
            ReservedDate = DateTime.Now,
            IsClaimed = false
        };

        db.ReservedBooks.Add(res);
        db.SaveChanges();

        Console.WriteLine($"\nКнигу \"{book.Title}\" ({count} шт.) успішно відкладено для {name} ({phone})!");
    }

    private static void ShowReservedBooks(BookstoreDbContext db)
    {
        Console.WriteLine("--- Список відкладених книг ---");
        var reservations = db.ReservedBooks
            .Include(r => r.Book)
            .OrderByDescending(r => r.ReservedDate)
            .ToList();

        if (reservations.Count == 0)
        {
            Console.WriteLine("Наразі немає відкладених книг.");
            return;
        }

        foreach (var r in reservations)
        {
            string status = r.IsClaimed ? "Забрано" : "Очікує покупця";
            Console.WriteLine($"Бронь #{r.Id}: \"{r.Book.Title}\" ({r.Quantity} шт.)");
            Console.WriteLine($"  Покупець: {r.CustomerName} (тел. {r.CustomerPhone})");
            Console.WriteLine($"  Дата:     {r.ReservedDate:yyyy-MM-dd HH:mm} | Статус: {status}");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowNewArrivals(BookstoreDbContext db)
    {
        Console.WriteLine("--- Список новинок книгарні ---");
        var news = db.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.Genre)
            .Include(b => b.Promotion)
            .OrderByDescending(b => b.PublishYear)
            .ThenByDescending(b => b.Id)
            .Take(10)
            .ToList();

        foreach (var b in news)
        {
            Console.WriteLine($"• \"{b.Title}\" ({b.PublishYear} р.) - {b.Author.FullName} [{b.Genre.Name}] | Ціна: {b.CurrentPrice:N2} грн");
        }
    }

    private static void ShowPopularityStatistics(BookstoreDbContext db)
    {
        Console.WriteLine("--- Аналітика та популярність ---");
        Console.WriteLine("Оберіть часовий період:");
        Console.WriteLine("1. За сьогодні (День)");
        Console.WriteLine("2. За останній тиждень");
        Console.WriteLine("3. За останній місяць");
        Console.WriteLine("4. За останній рік");
        Console.Write("Ваш вибір: ");
        string periodChoice = Console.ReadLine()?.Trim() ?? "2";

        DateTime fromDate = periodChoice switch
        {
            "1" => DateTime.Now.Date,
            "2" => DateTime.Now.AddDays(-7),
            "3" => DateTime.Now.AddDays(-30),
            "4" => DateTime.Now.AddDays(-365),
            _ => DateTime.Now.AddDays(-7)
        };

        var salesQuery = db.Sales
            .Include(s => s.Book)
            .ThenInclude(b => b.Author)
            .Include(s => s.Book)
            .ThenInclude(b => b.Genre)
            .Where(s => s.SaleDate >= fromDate);

        var topBooks = salesQuery
            .GroupBy(s => s.Book.Title)
            .Select(g => new { Title = g.Key, TotalSold = g.Sum(x => x.Quantity), Revenue = g.Sum(x => x.TotalAmount) })
            .OrderByDescending(x => x.TotalSold)
            .Take(5)
            .ToList();

        Console.WriteLine($"\n--- Найпопулярніші книги (з {fromDate:yyyy-MM-dd}) ---");
        if (topBooks.Count == 0)
        {
            Console.WriteLine("За цей період продажів ще не було.");
        }
        else
        {
            int rank = 1;
            foreach (var b in topBooks)
            {
                Console.WriteLine($"{rank++}. \"{b.Title}\" — продано: {b.TotalSold} прим. (на суму {b.Revenue:N2} грн)");
            }
        }

        var topAuthors = salesQuery
            .GroupBy(s => s.Book.Author.FullName)
            .Select(g => new { Author = g.Key, TotalSold = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.TotalSold)
            .Take(5)
            .ToList();

        Console.WriteLine($"\n--- Найпопулярніші автори ---");
        int aRank = 1;
        foreach (var a in topAuthors)
        {
            Console.WriteLine($"{aRank++}. {a.Author} — продано книг: {a.TotalSold} шт.");
        }

        var topGenres = salesQuery
            .GroupBy(s => s.Book.Genre.Name)
            .Select(g => new { Genre = g.Key, TotalSold = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.TotalSold)
            .Take(5)
            .ToList();

        Console.WriteLine($"\n--- Найпопулярніші жанри ---");
        int gRank = 1;
        foreach (var g in topGenres)
        {
            Console.WriteLine($"{gRank++}. {g.Genre} — продано книг: {g.TotalSold} шт.");
        }
    }

    private static Book? SelectBook(BookstoreDbContext db)
    {
        var books = db.Books.ToList();
        Console.WriteLine("Список доступних книг:");
        foreach (var b in books)
        {
            Console.WriteLine($"[{b.Id}] \"{b.Title}\" ({b.Quantity} шт.)");
        }
        Console.Write("Введіть ID книги: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            return db.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.Genre)
                .Include(b => b.PreviousBook)
                .Include(b => b.Promotion)
                .FirstOrDefault(b => b.Id == id);
        }
        Console.WriteLine("Невірний ID.");
        return null;
    }
}
