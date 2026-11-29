using System.Text;
using Microsoft.EntityFrameworkCore;

namespace dz;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        using var db = new ShopDbContext();
        DbInitializer.Initialize(db);

        bool running = true;
        while (running)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("          СИСТЕМА УПРАВЛІННЯ МАГАЗИНОМ (DATA ANNOTATIONS) ");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1. Переглянути магазини, міста та країни");
            Console.WriteLine("2. Переглянути співробітників, їх посади та магазини");
            Console.WriteLine("3. Переглянути товари та категорії");
            Console.WriteLine("4. Переглянути асортимент товарів у кожному магазині");
            Console.WriteLine("5. Додати новий товар");
            Console.WriteLine("6. Додати новий магазин");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("==========================================================");
            Console.Write("Оберіть дію: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowShops(db);
                    break;
                case "2":
                    ShowWorkers(db);
                    break;
                case "3":
                    ShowProducts(db);
                    break;
                case "4":
                    ShowShopAssortment(db);
                    break;
                case "5":
                    AddNewProduct(db);
                    break;
                case "6":
                    AddNewShop(db);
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

    private static void ShowShops(ShopDbContext db)
    {
        Console.WriteLine("--- Список магазинів ---");
        var shops = db.Shops
            .Include(s => s.City)
            .ThenInclude(c => c.Country)
            .ToList();

        foreach (var s in shops)
        {
            string parking = s.ParkingArea.HasValue ? $"{s.ParkingArea.Value} кв.м" : "немає";
            Console.WriteLine($"Магазин #{s.Id}: {s.Name}");
            Console.WriteLine($"  Адреса:    {s.Address}");
            Console.WriteLine($"  Місто:     {s.City.Name} ({s.City.Country.Name})");
            Console.WriteLine($"  Паркінг:   {parking}");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowWorkers(ShopDbContext db)
    {
        Console.WriteLine("--- Працівники магазинів ---");
        var workers = db.Workers
            .Include(w => w.Position)
            .Include(w => w.Shop)
            .ThenInclude(s => s.City)
            .ToList();

        foreach (var w in workers)
        {
            Console.WriteLine($"{w.Surname} {w.Name} (#{w.Id})");
            Console.WriteLine($"  Посада:   {w.Position.Name}");
            Console.WriteLine($"  Магазин:  {w.Shop.Name} ({w.Shop.City.Name})");
            Console.WriteLine($"  Зарплата: {w.Salary:N2} грн");
            Console.WriteLine($"  Email:    {w.Email}");
            Console.WriteLine($"  Телефон:  {w.PhoneNumber}");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowProducts(ShopDbContext db)
    {
        Console.WriteLine("--- Каталог товарів ---");
        var products = db.Products
            .Include(p => p.Category)
            .ToList();

        foreach (var p in products)
        {
            string catName = p.Category != null ? p.Category.Name : "Без категорії";
            string stockStr = p.IsInStock ? $"В наявності ({p.Quantity} шт.)" : "Немає в наявності";
            Console.WriteLine($"Товар #{p.Id}: {p.Name}");
            Console.WriteLine($"  Категорія: {catName}");
            Console.WriteLine($"  Ціна:      {p.Price:N2} грн");
            Console.WriteLine($"  Знижка:    {p.Discount}%");
            Console.WriteLine($"  Статус:    {stockStr}");
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void ShowShopAssortment(ShopDbContext db)
    {
        Console.WriteLine("--- Асортимент товарів у магазинах (Many-to-Many) ---");
        var shops = db.Shops
            .Include(s => s.City)
            .Include(s => s.Products)
            .ThenInclude(p => p.Category)
            .ToList();

        foreach (var s in shops)
        {
            Console.WriteLine($"Магазин: {s.Name} ({s.City.Name})");
            Console.WriteLine($"Кількість найменувань товарів: {s.Products.Count}");

            if (s.Products.Count == 0)
            {
                Console.WriteLine("  (товари не додано)");
            }
            else
            {
                foreach (var p in s.Products)
                {
                    Console.WriteLine($"  • {p.Name} - {p.Price:N2} грн ({p.Category?.Name ?? "Різне"})");
                }
            }
            Console.WriteLine(new string('-', 55));
        }
    }

    private static void AddNewProduct(ShopDbContext db)
    {
        Console.WriteLine("--- Додавання нового товару ---");
        Console.Write("Введіть назву товару: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть ціну: ");
        decimal price = decimal.TryParse(Console.ReadLine(), out decimal pr) ? pr : 0m;

        Console.Write("Введіть знижку (%): ");
        float discount = float.TryParse(Console.ReadLine(), out float d) ? d : 0f;

        Console.Write("Введіть кількість: ");
        int quantity = int.TryParse(Console.ReadLine(), out int q) ? q : 0;

        if (string.IsNullOrWhiteSpace(name) || price <= 0)
        {
            Console.WriteLine("Помилка: назва та коректна ціна є обов'язковими.");
            return;
        }

        var categories = db.Categories.ToList();
        Console.WriteLine("\nОберіть категорію:");
        foreach (var c in categories)
        {
            Console.WriteLine($"[{c.Id}] {c.Name}");
        }
        Console.Write("Введіть ID категорії (або Enter для пропуску): ");
        string catInput = Console.ReadLine()?.Trim() ?? "";
        int? categoryId = int.TryParse(catInput, out int cid) ? cid : null;

        var product = new Product
        {
            Name = name,
            Price = price,
            Discount = discount,
            Quantity = quantity,
            IsInStock = quantity > 0,
            CategoryId = categoryId
        };

        db.Products.Add(product);
        db.SaveChanges();

        Console.WriteLine($"\nТовар '{name}' успішно додано з ID #{product.Id}!");
    }

    private static void AddNewShop(ShopDbContext db)
    {
        Console.WriteLine("--- Додавання нового магазину ---");
        Console.Write("Введіть назву магазину: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Введіть адресу: ");
        string address = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Площа паркінгу (кв.м, необов'язково): ");
        string parkStr = Console.ReadLine()?.Trim() ?? "";
        int? parkingArea = int.TryParse(parkStr, out int pa) ? pa : null;

        var cities = db.Cities.Include(c => c.Country).ToList();
        Console.WriteLine("\nОберіть місто:");
        foreach (var c in cities)
        {
            Console.WriteLine($"[{c.Id}] {c.Name} ({c.Country.Name})");
        }
        Console.Write("Введіть ID міста: ");
        if (!int.TryParse(Console.ReadLine(), out int cityId) || !cities.Any(c => c.Id == cityId))
        {
            Console.WriteLine("Невірний ID міста.");
            return;
        }

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
        {
            Console.WriteLine("Помилка: назва та адреса обов'язкові.");
            return;
        }

        var shop = new Shop
        {
            Name = name,
            Address = address,
            CityId = cityId,
            ParkingArea = parkingArea
        };

        db.Shops.Add(shop);
        db.SaveChanges();

        Console.WriteLine($"\nМагазин '{name}' успішно додано з ID #{shop.Id}!");
    }
}
