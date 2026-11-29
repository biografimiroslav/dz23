using System.Text;
using Microsoft.EntityFrameworkCore;

namespace dz;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        using var db = new GymDbContext();
        DbInitializer.Initialize(db);

        bool running = true;
        while (running)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("          СИСТЕМА УПРАВЛІННЯ СПОРТЗАЛОМ (FLUENT API)      ");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1. Переглянути зали та тренерів (One-to-Many)");
            Console.WriteLine("2. Переглянути клієнтів та абонементи (One-to-One)");
            Console.WriteLine("3. Переглянути розклад персональних занять");
            Console.WriteLine("4. Переглянути відвідувачів по залах (Many-to-Many)");
            Console.WriteLine("5. Зареєструвати нового члена клубу з карткою");
            Console.WriteLine("6. Записати клієнта на тренування");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("==========================================================");
            Console.Write("Оберіть пункт меню: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowGymsAndTrainers(db);
                    break;
                case "2":
                    ShowMembersAndCards(db);
                    break;
                case "3":
                    ShowTrainingSessions(db);
                    break;
                case "4":
                    ShowGymMembers(db);
                    break;
                case "5":
                    RegisterNewMember(db);
                    break;
                case "6":
                    BookTrainingSession(db);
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
                try { Console.Clear(); } catch { }
            }
        }
    }

    private static void ShowGymsAndTrainers(GymDbContext db)
    {
        Console.WriteLine("--- Спортзали та їх тренерський склад (One-to-Many) ---");
        var gyms = db.Gyms
            .Include(g => g.Trainers)
            .ToList();

        foreach (var g in gyms)
        {
            Console.WriteLine($"Зал #{g.Id}: '{g.Name}'");
            Console.WriteLine($"  Адреса:  {g.Address}");
            Console.WriteLine($"  Телефон: {g.Phone}");
            Console.WriteLine($"  Тренери ({g.Trainers.Count}):");

            if (g.Trainers.Count == 0)
            {
                Console.WriteLine("    (тренерів поки немає)");
            }
            else
            {
                foreach (var t in g.Trainers)
                {
                    Console.WriteLine($"    • {t.FirstName} {t.LastName} | {t.Specialization} | Ставка: {t.Salary:N2} грн");
                }
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowMembersAndCards(GymDbContext db)
    {
        Console.WriteLine("--- Клієнти клубу та їх абонементи (One-to-One) ---");
        var members = db.Members
            .Include(m => m.MembershipCard)
            .ToList();

        foreach (var m in members)
        {
            Console.WriteLine($"Клієнт #{m.Id}: {m.FirstName} {m.LastName}");
            Console.WriteLine($"  Email:   {m.Email}");
            Console.WriteLine($"  Телефон: {m.Phone}");

            if (m.MembershipCard != null)
            {
                Console.WriteLine($"  Картка:  {m.MembershipCard.CardNumber} [{m.MembershipCard.Type}]");
                Console.WriteLine($"  Діє до:  {m.MembershipCard.ExpiryDate:yyyy-MM-dd} (Вартість: {m.MembershipCard.Price:N2} грн)");
            }
            else
            {
                Console.WriteLine("  Картка:  відсутня");
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowTrainingSessions(GymDbContext db)
    {
        Console.WriteLine("--- Заплановані тренування ---");
        var sessions = db.TrainingSessions
            .Include(s => s.Trainer)
            .Include(s => s.Member)
            .OrderBy(s => s.DateTime)
            .ToList();

        foreach (var s in sessions)
        {
            Console.WriteLine($"Заняття #{s.Id}: {s.Title}");
            Console.WriteLine($"  Дата й час: {s.DateTime:yyyy-MM-dd HH:mm} ({s.DurationMinutes} хв)");
            Console.WriteLine($"  Тренер:     {s.Trainer.FirstName} {s.Trainer.LastName}");
            Console.WriteLine($"  Клієнт:     {s.Member.FirstName} {s.Member.LastName}");
            Console.WriteLine($"  Вартість:   {s.Price:N2} грн");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowGymMembers(GymDbContext db)
    {
        Console.WriteLine("--- Закріплення клієнтів за залами (Many-to-Many) ---");
        var gyms = db.Gyms
            .Include(g => g.Members)
            .ToList();

        foreach (var g in gyms)
        {
            Console.WriteLine($"Спортзал: {g.Name}");
            Console.WriteLine($"Кількість постійних відвідувачів: {g.Members.Count}");

            foreach (var m in g.Members)
            {
                Console.WriteLine($"  • {m.FirstName} {m.LastName} ({m.Email})");
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void RegisterNewMember(GymDbContext db)
    {
        Console.WriteLine("--- Реєстрація нового клієнта та видача картки ---");
        Console.Write("Ім'я: ");
        string firstName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Прізвище: ");
        string lastName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Email: ");
        string email = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Телефон: ");
        string phone = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Помилка: ім'я та email обов'язкові!");
            return;
        }

        if (db.Members.Any(m => m.Email.ToLower() == email.ToLower()))
        {
            Console.WriteLine("Помилка: клієнт з таким email вже зареєстрований!");
            return;
        }

        Console.Write("Тип абонемента (Standard, Gold, VIP): ");
        string cardType = Console.ReadLine()?.Trim() ?? "Standard";
        decimal price = cardType.ToLower() switch
        {
            "vip" => 18000m,
            "gold" => 12000m,
            _ => 6500m
        };

        string cardNum = $"CARD-{cardType.ToUpper()}-{DateTime.UtcNow.Ticks % 100000:D5}";

        var member = new Member
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            MembershipCard = new MembershipCard
            {
                CardNumber = cardNum,
                Type = cardType,
                IssueDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddYears(1),
                Price = price
            }
        };

        var defaultGym = db.Gyms.FirstOrDefault();
        if (defaultGym != null)
        {
            member.Gyms.Add(defaultGym);
        }

        db.Members.Add(member);
        db.SaveChanges();

        Console.WriteLine($"\nКлієнта '{firstName} {lastName}' успішно зареєстровано!");
        Console.WriteLine($"Видано картку: {cardNum} ({cardType})");
    }

    private static void BookTrainingSession(GymDbContext db)
    {
        Console.WriteLine("--- Запис на індивідуальне тренування ---");
        var members = db.Members.ToList();
        Console.WriteLine("Оберіть клієнта:");
        foreach (var m in members)
        {
            Console.WriteLine($"[{m.Id}] {m.FirstName} {m.LastName}");
        }
        Console.Write("Введіть ID клієнта: ");
        if (!int.TryParse(Console.ReadLine(), out int memberId) || !members.Any(m => m.Id == memberId))
        {
            Console.WriteLine("Невірний ID клієнта.");
            return;
        }

        var trainers = db.Trainers.ToList();
        Console.WriteLine("\nОберіть тренера:");
        foreach (var t in trainers)
        {
            Console.WriteLine($"[{t.Id}] {t.FirstName} {t.LastName} ({t.Specialization})");
        }
        Console.Write("Введіть ID тренера: ");
        if (!int.TryParse(Console.ReadLine(), out int trainerId) || !trainers.Any(t => t.Id == trainerId))
        {
            Console.WriteLine("Невірний ID тренера.");
            return;
        }

        Console.Write("Тема/назва заняття: ");
        string title = Console.ReadLine()?.Trim() ?? "Загальне тренування";

        var session = new TrainingSession
        {
            Title = title,
            DateTime = DateTime.Now.AddDays(1).Date.AddHours(14),
            DurationMinutes = 60,
            Price = 500m,
            TrainerId = trainerId,
            MemberId = memberId
        };

        db.TrainingSessions.Add(session);
        db.SaveChanges();

        Console.WriteLine($"\nЗаняття '{title}' успішно призначено на {session.DateTime:dd.MM.yyyy HH:mm}!");
    }
}
