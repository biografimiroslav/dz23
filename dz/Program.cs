using System.Text;
using Microsoft.EntityFrameworkCore;

namespace dz;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        using var db = new AirlineDbContext();
        DbInitializer.Initialize(db);

        bool running = true;
        while (running)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("         СИСТЕМА УПРАВЛІННЯ АВІАПЕРЕЛЬОТАМИ (EF CORE)     ");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1. Переглянути рейси та закріплені літаки (One-to-Many)");
            Console.WriteLine("2. Переглянути клієнтів та їхні акаунти (One-to-One)");
            Console.WriteLine("3. Переглянути рейси та зареєстрованих клієнтів (Many-to-Many)");
            Console.WriteLine("4. Переглянути історію перельотів конкретного клієнта");
            Console.WriteLine("5. Додати новий літак");
            Console.WriteLine("6. Зареєструвати нового клієнта з акаунтом");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("==========================================================");
            Console.Write("Оберіть опцію: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowFlightsWithAirplanes(db);
                    break;
                case "2":
                    ShowClientsWithAccounts(db);
                    break;
                case "3":
                    ShowFlightsWithPassengers(db);
                    break;
                case "4":
                    ShowClientFlightHistory(db);
                    break;
                case "5":
                    AddNewAirplane(db);
                    break;
                case "6":
                    AddNewClient(db);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Завершення роботи.");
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

    private static void ShowFlightsWithAirplanes(AirlineDbContext db)
    {
        Console.WriteLine("--- Рейси та закріплені літаки (Зв'язок One-to-Many) ---");
        var flights = db.Flights
            .Include(f => f.Airplane)
            .OrderBy(f => f.DepartureTime)
            .ToList();

        foreach (var f in flights)
        {
            Console.WriteLine($"Рейс №: {f.FlightNumber}");
            Console.WriteLine($"  Маршрут: {f.DeparturePlace} -> {f.ArrivalPlace}");
            Console.WriteLine($"  Виліт:   {f.DepartureTime:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"  Приліт:  {f.ArrivalTime:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"  Літак:   {f.Airplane.Model} ({f.Airplane.Type}, Країна: {f.Airplane.Country}, Місць: {f.Airplane.MaxPassengers})");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowClientsWithAccounts(AirlineDbContext db)
    {
        Console.WriteLine("--- Клієнти та їхні акаунти (Зв'язок One-to-One) ---");
        var clients = db.Clients
            .Include(c => c.Account)
            .ToList();

        foreach (var c in clients)
        {
            Console.WriteLine($"Клієнт #{c.Id}: {c.FirstName} {c.LastName}");
            Console.WriteLine($"  Email: {c.Email}");
            Console.WriteLine($"  Стать: {c.Gender}");
            if (c.Account != null)
            {
                Console.WriteLine($"  Акаунт: Логін = '{c.Account.Login}', Пароль = '{c.Account.Password}'");
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowFlightsWithPassengers(AirlineDbContext db)
    {
        Console.WriteLine("--- Рейси та список клієнтів (Зв'язок Many-to-Many) ---");
        var flights = db.Flights
            .Include(f => f.Clients)
            .ToList();

        foreach (var f in flights)
        {
            Console.WriteLine($"Рейс {f.FlightNumber} ({f.DeparturePlace} -> {f.ArrivalPlace})");
            Console.WriteLine($"Зареєстровано пасажирів ({f.Clients.Count}):");

            if (f.Clients.Count == 0)
            {
                Console.WriteLine("  (наразі пасажирів немає)");
            }
            else
            {
                foreach (var client in f.Clients)
                {
                    Console.WriteLine($"  • {client.FirstName} {client.LastName} ({client.Email})");
                }
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowClientFlightHistory(AirlineDbContext db)
    {
        Console.WriteLine("--- Історія перельотів клієнта ---");
        var clients = db.Clients.ToList();
        foreach (var c in clients)
        {
            Console.WriteLine($"[{c.Id}] {c.FirstName} {c.LastName}");
        }

        Console.Write("\nВведіть ID клієнта: ");
        if (!int.TryParse(Console.ReadLine(), out int clientId))
        {
            Console.WriteLine("Некоректний ID.");
            return;
        }

        var client = db.Clients
            .Include(c => c.Flights)
            .ThenInclude(f => f.Airplane)
            .FirstOrDefault(c => c.Id == clientId);

        if (client == null)
        {
            Console.WriteLine("Клієнта не знайдено.");
            return;
        }

        Console.WriteLine($"\nПерельоти клієнта {client.FirstName} {client.LastName}:");
        if (client.Flights.Count == 0)
        {
            Console.WriteLine("Клієнт ще не має заброньованих рейсів.");
            return;
        }

        foreach (var fl in client.Flights)
        {
            Console.WriteLine($"  - Рейс {fl.FlightNumber}: {fl.DeparturePlace} -> {fl.ArrivalPlace} на літаку {fl.Airplane.Model} ({fl.DepartureTime:dd.MM.yyyy HH:mm})");
        }
    }

    private static void AddNewAirplane(AirlineDbContext db)
    {
        Console.WriteLine("--- Додавання нового літака ---");
        Console.Write("Введіть модель (наприклад, Airbus A350): ");
        string model = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть тип (наприклад, Далекомагістральний): ");
        string type = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть максимальну кількість пасажирів: ");
        int maxPass = int.TryParse(Console.ReadLine(), out int m) ? m : 150;

        Console.Write("Введіть країну виробника: ");
        string country = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(model))
        {
            Console.WriteLine("Помилка: модель не може бути порожньою.");
            return;
        }

        var plane = new Airplane
        {
            Model = model,
            Type = type,
            MaxPassengers = maxPass,
            Country = country
        };

        db.Airplanes.Add(plane);
        db.SaveChanges();
        Console.WriteLine($"\nЛітак '{model}' успішно додано до бази даних з ID {plane.Id}!");
    }

    private static void AddNewClient(AirlineDbContext db)
    {
        Console.WriteLine("--- Реєстрація нового клієнта з акаунтом ---");
        Console.Write("Введіть ім'я: ");
        string firstName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть прізвище: ");
        string lastName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть пошту: ");
        string email = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть стать: ");
        string gender = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть бажаний логін для акаунта: ");
        string login = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть пароль для акаунта: ");
        string password = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(login))
        {
            Console.WriteLine("Помилка: ім'я та логін є обов'язковими.");
            return;
        }

        if (db.Accounts.Any(a => a.Login.ToLower() == login.ToLower()))
        {
            Console.WriteLine($"Помилка: акаунт з логіном '{login}' вже існує!");
            return;
        }

        var client = new Client
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Gender = gender,
            Account = new Account
            {
                Login = login,
                Password = password
            }
        };

        db.Clients.Add(client);
        db.SaveChanges();

        Console.WriteLine($"\nКлієнта '{firstName} {lastName}' та його акаунт успішно створено!");
    }
}
