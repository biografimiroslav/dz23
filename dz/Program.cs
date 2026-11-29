using System.Text;
using Microsoft.Extensions.Configuration;

namespace dz;

internal class Program
{
    private static ILibraryRepository _repo = null!;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string connectionString = LoadConnectionString();
        _repo = new LibraryRepository(connectionString);

        bool running = true;
        while (running)
        {
            PrintMenu();
            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddNewBook();
                    break;
                case "2":
                    ShowVisitorsCount();
                    break;
                case "3":
                    ShowDebtors();
                    break;
                case "4":
                    ShowAuthorsOfBook();
                    break;
                case "5":
                    ShowAvailableBooks();
                    break;
                case "6":
                    ShowBooksBorrowedByVisitor();
                    break;
                case "7":
                    ClearAllDebts();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Завершення роботи програми.");
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nНатисніть Enter для продовження...");
                Console.ReadLine();
            }
        }
    }

    private static string LoadConnectionString()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

        var config = builder.Build();
        string connStr = config.GetConnectionString("LibraryDb") ?? "";

        if (string.IsNullOrWhiteSpace(connStr))
        {
            connStr = "Server=(localdb)\\mssqllocaldb;Database=LibraryDb;Integrated Security=True;TrustServerCertificate=True;";
        }

        return connStr;
    }

    private static void PrintMenu()
    {
        try { Console.Clear(); } catch { }
        Console.WriteLine("==========================================================");
        Console.WriteLine("             СИСТЕМА УПРАВЛІННЯ БІБЛІОТЕКОЮ               ");
        Console.WriteLine("==========================================================");
        Console.WriteLine("1. Додати нову книгу в бібліотеку");
        Console.WriteLine("2. Вивести кількість зареєстрованих користувачів");
        Console.WriteLine("3. Вивести список боржників");
        Console.WriteLine("4. Вивести список авторів певної книги");
        Console.WriteLine("5. Вивести список книг, доступних в даний момент");
        Console.WriteLine("6. Вивести список книг на руках у певного користувача");
        Console.WriteLine("7. Очистити заборгованості всіх боржників");
        Console.WriteLine("0. Вихід");
        Console.WriteLine("==========================================================");
        Console.Write("Оберіть дію: ");
    }

    private static void AddNewBook()
    {
        Console.WriteLine("--- Додавання нової книги ---");
        string title = ReadString("Введіть назву книги: ");
        int year = ReadInt("Введіть рік видання: ", min: 1000, max: DateTime.Now.Year + 1);

        var allAuthors = _repo.GetAllAuthors();
        Console.WriteLine("\nСписок доступних авторів:");
        foreach (var a in allAuthors)
        {
            Console.WriteLine($"  [{a.Id}] {a.FullName}");
        }

        var selectedAuthorIds = new List<int>();
        Console.WriteLine("\nВведіть ID авторів через кому або пробіл (наприклад: 1, 3):");
        string rawIds = Console.ReadLine() ?? "";
        var parts = rawIds.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            if (int.TryParse(part, out int id) && allAuthors.Any(a => a.Id == id))
            {
                if (!selectedAuthorIds.Contains(id))
                {
                    selectedAuthorIds.Add(id);
                }
            }
        }

        if (selectedAuthorIds.Count == 0)
        {
            Console.WriteLine("Не обрано жодного існуючого автора. Додамо нового автора.");
            string authorName = ReadString("Введіть ім'я автора: ");
            string authorSurname = ReadString("Введіть прізвище автора: ");
            _repo.AddAuthor(authorName, authorSurname);

            allAuthors = _repo.GetAllAuthors();
            var newAuthor = allAuthors.LastOrDefault();
            if (newAuthor != default)
            {
                selectedAuthorIds.Add(newAuthor.Id);
            }
        }

        try
        {
            _repo.AddBook(title, year, selectedAuthorIds);
            Console.WriteLine($"\nКнигу '{title}' успішно додано до каталогу бібліотеки!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nПомилка при додаванні книги: {ex.Message}");
        }
    }

    private static void ShowVisitorsCount()
    {
        Console.WriteLine("--- Кількість зареєстрованих користувачів ---");
        int count = _repo.GetVisitorsCount();
        Console.WriteLine($"Загальна кількість зареєстрованих відвідувачів: {count}");
    }

    private static void ShowDebtors()
    {
        Console.WriteLine("--- Список боржників бібліотеки ---");
        var debtors = _repo.GetDebtors();

        if (debtors.Count == 0)
        {
            Console.WriteLine("Наразі боржників немає. Всі книги повернено вчасно!");
            return;
        }

        Console.WriteLine($"Знайдено боржників: {debtors.Count}\n");
        foreach (var d in debtors)
        {
            Console.WriteLine($"  - {d}");
        }
    }

    private static void ShowAuthorsOfBook()
    {
        Console.WriteLine("--- Список авторів книги ---");
        var books = _repo.GetAllBooks();

        Console.WriteLine("Каталог книг:");
        foreach (var b in books)
        {
            Console.WriteLine($"  ID {b.Id}: {b.Title}");
        }

        int bookId = ReadInt("\nВведіть ID книги: ", min: 1);
        var authors = _repo.GetAuthorsByBookId(bookId);

        if (authors.Count == 0)
        {
            Console.WriteLine("Книгу з таким ID не знайдено або у неї немає прив'язаних авторів.");
            return;
        }

        var book = books.FirstOrDefault(b => b.Id == bookId);
        string bookTitle = book != default ? book.Title : $"#{bookId}";

        Console.WriteLine($"\nАвтори книги \"{bookTitle}\":");
        foreach (var author in authors)
        {
            Console.WriteLine($"  • {author}");
        }
    }

    private static void ShowAvailableBooks()
    {
        Console.WriteLine("--- Книги, доступні для видачі в даний момент ---");
        var available = _repo.GetAvailableBooks();

        if (available.Count == 0)
        {
            Console.WriteLine("Наразі всі примірники книг видані читачам.");
            return;
        }

        Console.WriteLine("{0,-6} | {1,-40} | {2,-6}", "ID", "Назва книги", "Рік");
        Console.WriteLine(new string('-', 60));

        foreach (var b in available)
        {
            Console.WriteLine("{0,-6} | {1,-40} | {2,-6}", b.Id, b.Title, b.Year);
        }
        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"Всього вільних найменувань: {available.Count}");
    }

    private static void ShowBooksBorrowedByVisitor()
    {
        Console.WriteLine("--- Книги на руках у користувача ---");
        var visitors = _repo.GetAllVisitors();

        Console.WriteLine("Список зареєстрованих користувачів:");
        foreach (var v in visitors)
        {
            Console.WriteLine($"  ID {v.Id}: {v.FullName}");
        }

        int visitorId = ReadInt("\nВведіть ID користувача: ", min: 1);
        var borrowed = _repo.GetBooksBorrowedByVisitor(visitorId);

        var visitor = visitors.FirstOrDefault(v => v.Id == visitorId);
        string visitorName = visitor != default ? visitor.FullName : $"ID {visitorId}";

        if (borrowed.Count == 0)
        {
            Console.WriteLine($"У користувача '{visitorName}' немає неповернутих книг.");
            return;
        }

        Console.WriteLine($"\nКниги на руках у '{visitorName}':");
        Console.WriteLine("{0,-6} | {1,-40} | {2,-12}", "ID", "Назва книги", "Дата видачі");
        Console.WriteLine(new string('-', 65));

        foreach (var item in borrowed)
        {
            Console.WriteLine("{0,-6} | {1,-40} | {2,-12:yyyy-MM-dd}", item.Id, item.Title, item.BorrowDate);
        }
    }

    private static void ClearAllDebts()
    {
        Console.WriteLine("--- Очищення заборгованостей ---");
        Console.Write("Ви дійсно бажаєте зняти статус боржника з усіх користувачів? (т/н): ");
        string ans = Console.ReadLine()?.Trim().ToLower() ?? "";

        if (ans == "т" || ans == "так" || ans == "y" || ans == "yes")
        {
            try
            {
                _repo.ClearAllDebts();
                Console.WriteLine("\nЗаборгованості всіх боржників успішно очищено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nПомилка: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("\nОперацію скасовано.");
        }
    }

    private static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    private static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max)
            {
                return val;
            }
            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }
}
