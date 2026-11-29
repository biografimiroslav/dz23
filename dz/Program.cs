using System.Text;
using Microsoft.EntityFrameworkCore;

namespace dz;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        using var db = new GamesDbContext();
        DbInitializer.Initialize(db);

        bool running = true;
        while (running)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("          СИСТЕМА ОБЛІКУ ІГОР ТА СТУДІЙ (EF CORE MIGRATIONS)");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1. Показати список ігор та їх студій");
            Console.WriteLine("2. Показати студії, їх країни та філії у містах");
            Console.WriteLine("3. Додати нову студію (з перевіркою на існування)");
            Console.WriteLine("4. Редагувати дані існуючої студії");
            Console.WriteLine("5. Видалити студію (пошук за назвою з підтвердженням)");
            Console.WriteLine("6. Додати нову філію студії");
            Console.WriteLine("7. Додати нову гру");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("==========================================================");
            Console.Write("Оберіть дію: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowGames(db);
                    break;
                case "2":
                    ShowStudiosAndBranches(db);
                    break;
                case "3":
                    AddNewStudio(db);
                    break;
                case "4":
                    EditStudio(db);
                    break;
                case "5":
                    DeleteStudioByName(db);
                    break;
                case "6":
                    AddNewBranch(db);
                    break;
                case "7":
                    AddNewGame(db);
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
                Console.WriteLine("\nНатисніть Enter для повернення в меню...");
                Console.ReadLine();
                try { Console.Clear(); } catch { }
            }
        }
    }

    private static void ShowGames(GamesDbContext db)
    {
        Console.WriteLine("--- Каталог комп'ютерних ігор ---");
        var games = db.Games
            .Include(g => g.Studio)
            .ThenInclude(s => s.Country)
            .OrderBy(g => g.Title)
            .ToList();

        foreach (var g in games)
        {
            Console.WriteLine($"Гра: \"{g.Title}\" ({g.ReleaseYear})");
            Console.WriteLine($"  Жанр:     {g.Genre}");
            Console.WriteLine($"  Режим:    {g.GameMode}");
            Console.WriteLine($"  Студія:   {g.Studio.Name} ({g.Studio.Country.Name})");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowStudiosAndBranches(GamesDbContext db)
    {
        Console.WriteLine("--- Ігрові студії, країни та філії у містах ---");
        var studios = db.Studios
            .Include(s => s.Country)
            .Include(s => s.Branches)
            .ThenInclude(b => b.City)
            .Include(s => s.Games)
            .ToList();

        foreach (var s in studios)
        {
            Console.WriteLine($"Студія: {s.Name}");
            Console.WriteLine($"  Країна штаб-квартири: {s.Country.Name}");
            Console.WriteLine($"  Рік заснування:       {s.FoundationYear}");
            Console.WriteLine($"  Кількість випущених ігор: {s.Games.Count}");
            Console.WriteLine($"  Філії у містах ({s.Branches.Count}):");

            if (s.Branches.Count == 0)
            {
                Console.WriteLine("    (відомостей про додаткові філії немає)");
            }
            else
            {
                foreach (var b in s.Branches)
                {
                    Console.WriteLine($"    • Місто: {b.City.Name} | Адреса: {b.Address}");
                }
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void AddNewStudio(GamesDbContext db)
    {
        Console.WriteLine("--- Додавання нової студії ---");
        Console.Write("Введіть назву студії: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Назва студії не може бути порожньою.");
            return;
        }

        bool exists = db.Studios.Any(s => s.Name.ToLower() == name.ToLower());
        if (exists)
        {
            Console.WriteLine($"\nУвага: студія з назвою '{name}' вже існує в базі даних!");
            return;
        }

        Console.Write("Введіть рік заснування: ");
        int year = int.TryParse(Console.ReadLine(), out int y) ? y : DateTime.Now.Year;

        var countries = db.Countries.ToList();
        Console.WriteLine("\nОберіть країну студії:");
        foreach (var c in countries)
        {
            Console.WriteLine($"[{c.Id}] {c.Name}");
        }
        Console.Write("Введіть ID країни (або введіть 0 для створення нової): ");
        int countryId = int.TryParse(Console.ReadLine(), out int cid) ? cid : 0;

        Country? country = null;
        if (countryId == 0 || !countries.Any(c => c.Id == countryId))
        {
            Console.Write("Введіть назву нової країни: ");
            string newCountryName = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(newCountryName))
            {
                Console.WriteLine("Назва країни обов'язкова.");
                return;
            }
            country = new Country { Name = newCountryName };
            db.Countries.Add(country);
            db.SaveChanges();
        }
        else
        {
            country = db.Countries.First(c => c.Id == countryId);
        }

        var studio = new Studio
        {
            Name = name,
            FoundationYear = year,
            Country = country
        };

        db.Studios.Add(studio);
        db.SaveChanges();

        Console.WriteLine($"\nСтудію '{name}' успішно додано до бази даних з ID {studio.Id}!");
    }

    private static void EditStudio(GamesDbContext db)
    {
        Console.WriteLine("--- Редагування даних існуючої студії ---");
        var studios = db.Studios.Include(s => s.Country).ToList();
        foreach (var s in studios)
        {
            Console.WriteLine($"[{s.Id}] {s.Name} ({s.Country.Name}, {s.FoundationYear})");
        }

        Console.Write("\nВведіть ID студії для редагування: ");
        if (!int.TryParse(Console.ReadLine(), out int studioId))
        {
            Console.WriteLine("Невірний ID.");
            return;
        }

        var studio = db.Studios.Include(s => s.Country).FirstOrDefault(s => s.Id == studioId);
        if (studio == null)
        {
            Console.WriteLine("Студію з таким ID не знайдено.");
            return;
        }

        Console.WriteLine($"\nРедагування студії '{studio.Name}'. Натисніть Enter, щоб залишити без змін.");

        Console.Write($"Нова назва [{studio.Name}]: ");
        string newName = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(newName) && newName != studio.Name)
        {
            bool duplicate = db.Studios.Any(s => s.Id != studio.Id && s.Name.ToLower() == newName.ToLower());
            if (duplicate)
            {
                Console.WriteLine($"Помилка: студія з назвою '{newName}' вже зареєстрована!");
                return;
            }
            studio.Name = newName;
        }

        Console.Write($"Новий рік заснування [{studio.FoundationYear}]: ");
        string yearInput = Console.ReadLine()?.Trim() ?? "";
        if (int.TryParse(yearInput, out int newYear) && newYear > 1950 && newYear <= DateTime.Now.Year)
        {
            studio.FoundationYear = newYear;
        }

        Console.WriteLine($"Поточна країна: {studio.Country.Name}");
        Console.Write("Бажаєте змінити країну? (т/н): ");
        string changeCountry = Console.ReadLine()?.Trim().ToLower() ?? "";
        if (changeCountry == "т" || changeCountry == "так" || changeCountry == "y")
        {
            var countries = db.Countries.ToList();
            Console.WriteLine("Список країн:");
            foreach (var c in countries)
            {
                Console.WriteLine($"[{c.Id}] {c.Name}");
            }
            Console.Write("Введіть ID країни: ");
            if (int.TryParse(Console.ReadLine(), out int newCid) && countries.Any(c => c.Id == newCid))
            {
                studio.CountryId = newCid;
            }
        }

        db.SaveChanges();
        Console.WriteLine($"\nДані студії '{studio.Name}' успішно оновлено!");
    }

    private static void DeleteStudioByName(GamesDbContext db)
    {
        Console.WriteLine("--- Видалення студії за назвою ---");
        Console.Write("Введіть назву студії для видалення: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Назва не може бути порожньою.");
            return;
        }

        var studio = db.Studios
            .Include(s => s.Games)
            .Include(s => s.Branches)
            .FirstOrDefault(s => s.Name.ToLower() == name.ToLower());

        if (studio == null)
        {
            Console.WriteLine($"Студію з назвою '{name}' не знайдено.");
            return;
        }

        Console.WriteLine($"\nЗнайдено студію: '{studio.Name}' (ігор: {studio.Games.Count}, філій: {studio.Branches.Count}).");
        Console.Write($"Ви дійсно бажаєте видалити студію '{studio.Name}' та всі пов'язані дані? (т/н): ");
        string answer = Console.ReadLine()?.Trim().ToLower() ?? "";

        if (answer == "т" || answer == "так" || answer == "y" || answer == "yes")
        {
            db.Studios.Remove(studio);
            db.SaveChanges();
            Console.WriteLine($"\nСтудію '{studio.Name}' успішно видалено!");
        }
        else
        {
            Console.WriteLine("\nВидалення скасовано користувачем.");
        }
    }

    private static void AddNewBranch(GamesDbContext db)
    {
        Console.WriteLine("--- Додавання нової філії для студії ---");
        var studios = db.Studios.ToList();
        Console.WriteLine("Оберіть студію:");
        foreach (var s in studios)
        {
            Console.WriteLine($"[{s.Id}] {s.Name}");
        }
        Console.Write("Введіть ID студії: ");
        if (!int.TryParse(Console.ReadLine(), out int sId) || !studios.Any(s => s.Id == sId))
        {
            Console.WriteLine("Невірний ID студії.");
            return;
        }

        var cities = db.Cities.Include(c => c.Country).ToList();
        Console.WriteLine("\nОберіть місто:");
        foreach (var c in cities)
        {
            Console.WriteLine($"[{c.Id}] {c.Name} ({c.Country.Name})");
        }
        Console.Write("Введіть ID міста: ");
        if (!int.TryParse(Console.ReadLine(), out int cId) || !cities.Any(c => c.Id == cId))
        {
            Console.WriteLine("Невірний ID міста.");
            return;
        }

        Console.Write("Введіть адресу філії: ");
        string address = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(address))
        {
            Console.WriteLine("Адреса обов'язкова.");
            return;
        }

        var branch = new StudioBranch
        {
            StudioId = sId,
            CityId = cId,
            Address = address
        };

        db.StudioBranches.Add(branch);
        db.SaveChanges();

        Console.WriteLine("\nФілію успішно додано!");
    }

    private static void AddNewGame(GamesDbContext db)
    {
        Console.WriteLine("--- Додавання нової гри ---");
        Console.Write("Введіть назву гри: ");
        string title = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть жанр: ");
        string genre = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть рік виходу: ");
        int year = int.TryParse(Console.ReadLine(), out int y) ? y : DateTime.Now.Year;

        Console.Write("Введіть режим гри (Single-player / Multiplayer): ");
        string mode = Console.ReadLine()?.Trim() ?? "Single-player";

        var studios = db.Studios.ToList();
        Console.WriteLine("\nОберіть студію-розробника:");
        foreach (var s in studios)
        {
            Console.WriteLine($"[{s.Id}] {s.Name}");
        }
        Console.Write("Введіть ID студії: ");
        if (!int.TryParse(Console.ReadLine(), out int sId) || !studios.Any(s => s.Id == sId))
        {
            Console.WriteLine("Невірний ID студії.");
            return;
        }

        var game = new Game
        {
            Title = title,
            Genre = genre,
            ReleaseYear = year,
            GameMode = mode,
            StudioId = sId
        };

        db.Games.Add(game);
        db.SaveChanges();

        Console.WriteLine($"\nГру \"{title}\" успішно додано!");
    }
}
