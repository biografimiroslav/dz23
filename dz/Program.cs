using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace dz;

internal class Program
{
    private static string _connectionString = string.Empty;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        LoadConnectionString();
        EnsureDatabaseInitialized();

        bool running = true;
        while (running)
        {
            PrintMenu();
            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddNewSale();
                    break;
                case "2":
                    ShowSalesByPeriod();
                    break;
                case "3":
                    ShowLastPurchaseByCustomerName();
                    break;
                case "4":
                    DeletePersonById();
                    break;
                case "5":
                    ShowTopSeller();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Роботу завершено.");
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

    private static void LoadConnectionString()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

        var config = builder.Build();
        _connectionString = config.GetConnectionString("SalesDb") ?? "";

        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            _connectionString = "Server=(localdb)\\mssqllocaldb;Database=SalesDb;Integrated Security=True;TrustServerCertificate=True;";
        }
    }

    private static void EnsureDatabaseInitialized()
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            string originalDb = builder.InitialCatalog;

            builder.InitialCatalog = "master";
            using (var masterConn = new SqlConnection(builder.ConnectionString))
            {
                masterConn.Open();
                string checkDbQuery = "SELECT database_id FROM sys.databases WHERE name = @dbName";
                using var cmd = new SqlCommand(checkDbQuery, masterConn);
                cmd.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = originalDb;
                var res = cmd.ExecuteScalar();

                if (res == null)
                {
                    using var createCmd = new SqlCommand($"CREATE DATABASE [{originalDb}]", masterConn);
                    createCmd.ExecuteNonQuery();
                }
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string createTablesSql = @"
                IF OBJECT_ID('Customers', 'U') IS NULL
                BEGIN
                    CREATE TABLE Customers (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Name nvarchar(100) NOT NULL,
                        Surname nvarchar(100) NOT NULL
                    );
                END;

                IF OBJECT_ID('Sellers', 'U') IS NULL
                BEGIN
                    CREATE TABLE Sellers (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Name nvarchar(100) NOT NULL,
                        Surname nvarchar(100) NOT NULL
                    );
                END;

                IF OBJECT_ID('Sales', 'U') IS NULL
                BEGIN
                    CREATE TABLE Sales (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        CustomerId int NOT NULL FOREIGN KEY REFERENCES Customers(Id) ON DELETE CASCADE,
                        SellerId int NOT NULL FOREIGN KEY REFERENCES Sellers(Id) ON DELETE CASCADE,
                        Amount money NOT NULL,
                        SaleDate date NOT NULL
                    );
                END;";

                using (var cmd = new SqlCommand(createTablesSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string countSql = "SELECT COUNT(*) FROM Customers";
                using (var cmd = new SqlCommand(countSql, conn))
                {
                    int count = (int)(cmd.ExecuteScalar() ?? 0);
                    if (count == 0)
                    {
                        string seedSql = @"
                        INSERT INTO Customers (Name, Surname) VALUES 
                        (N'Олександр', N'Петренко'),
                        (N'Марія', N'Ковальчук'),
                        (N'Іван', N'Мельник'),
                        (N'Ольга', N'Шевченко');

                        INSERT INTO Sellers (Name, Surname) VALUES 
                        (N'Дмитро', N'Бондар'),
                        (N'Анна', N'Лисенко'),
                        (N'Максим', N'Ткаченко');

                        INSERT INTO Sales (CustomerId, SellerId, Amount, SaleDate) VALUES 
                        (1, 1, 1500.00, '2026-11-01'),
                        (2, 1, 2300.50, '2026-11-05'),
                        (3, 2, 750.00, '2026-11-10'),
                        (1, 3, 3100.00, '2026-11-15'),
                        (4, 2, 1200.00, '2026-11-20'),
                        (2, 3, 4500.00, '2026-11-25');";

                        using var seedCmd = new SqlCommand(seedSql, conn);
                        seedCmd.ExecuteNonQuery();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Попередження при підключенні до БД: {ex.Message}");
        }
    }

    private static void PrintMenu()
    {
        try { Console.Clear(); } catch { }
        Console.WriteLine("=================================================");
        Console.WriteLine("          СИСТЕМА УПРАВЛІННЯ ПРОДАЖАМИ           ");
        Console.WriteLine("=================================================");
        Console.WriteLine("1. Додати нову продажу/покупку");
        Console.WriteLine("2. Відобразити продажі за певний період");
        Console.WriteLine("3. Показати останню покупку клієнта за ПІБ");
        Console.WriteLine("4. Видалити продавця або покупця по ID");
        Console.WriteLine("5. Показати найуспішнішого продавця (за сумою)");
        Console.WriteLine("0. Вихід");
        Console.WriteLine("=================================================");
        Console.Write("Оберіть дію: ");
    }

    private static void AddNewSale()
    {
        Console.WriteLine("--- Додавання нової угоди ---");

        PrintCustomersList();
        int customerId = ReadInt("Введіть ID покупця: ", min: 1);

        PrintSellersList();
        int sellerId = ReadInt("Введіть ID продавця: ", min: 1);

        decimal amount = ReadDecimal("Введіть суму продажу (грн): ", min: 0.01m);
        DateTime saleDate = ReadDate("Введіть дату продажу (рррр-мм-дд або Enter для поточної дати): ", allowToday: true);

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
            INSERT INTO Sales (CustomerId, SellerId, Amount, SaleDate) 
            VALUES (@customerId, @sellerId, @amount, @saleDate);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@customerId", SqlDbType.Int).Value = customerId;
        command.Parameters.Add("@sellerId", SqlDbType.Int).Value = sellerId;
        command.Parameters.Add("@amount", SqlDbType.Money).Value = amount;
        command.Parameters.Add("@saleDate", SqlDbType.Date).Value = saleDate.Date;

        try
        {
            var insertedId = command.ExecuteScalar();
            Console.WriteLine($"\nУспішно додано продаж! Новий ID продажу: {insertedId}");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"\nПомилка додавання: {ex.Message}");
        }
    }

    private static void ShowSalesByPeriod()
    {
        Console.WriteLine("--- Продажі за період ---");
        DateTime startDate = ReadDate("Введіть початкову дату періоду (рррр-мм-дд): ");
        DateTime endDate = ReadDate("Введіть кінцеву дату періоду (рррр-мм-дд): ");

        if (startDate > endDate)
        {
            var temp = startDate;
            startDate = endDate;
            endDate = temp;
        }

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
            SELECT 
                s.Id,
                c.Name + ' ' + c.Surname AS Customer,
                sel.Name + ' ' + sel.Surname AS Seller,
                s.Amount,
                s.SaleDate
            FROM Sales s
            JOIN Customers c ON s.CustomerId = c.Id
            JOIN Sellers sel ON s.SellerId = sel.Id
            WHERE s.SaleDate BETWEEN @start AND @end
            ORDER BY s.SaleDate, s.Id;";

        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@start", SqlDbType.Date).Value = startDate.Date;
        command.Parameters.Add("@end", SqlDbType.Date).Value = endDate.Date;

        using var reader = command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("\nЗа обраний період продажів не знайдено.");
            return;
        }

        Console.WriteLine("\n{0,-6} | {1,-24} | {2,-24} | {3,-12} | {4,-12}",
            "ID", "Покупець", "Продавець", "Сума (грн)", "Дата");
        Console.WriteLine(new string('-', 88));

        decimal totalSum = 0;
        int count = 0;

        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string customer = reader.GetString(1);
            string seller = reader.GetString(2);
            decimal amount = reader.GetDecimal(3);
            DateTime date = reader.GetDateTime(4);

            totalSum += amount;
            count++;

            Console.WriteLine("{0,-6} | {1,-24} | {2,-24} | {3,-12:F2} | {4,-12:yyyy-MM-dd}",
                id, customer, seller, amount, date);
        }

        Console.WriteLine(new string('-', 88));
        Console.WriteLine($"Всього записів: {count} | Загальна сума: {totalSum:F2} грн");
    }

    private static void ShowLastPurchaseByCustomerName()
    {
        Console.WriteLine("--- Остання покупка клієнта ---");
        string name = ReadString("Введіть ім'я покупця: ");
        string surname = ReadString("Введіть прізвище покупця: ");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
            SELECT TOP 1
                s.Id,
                c.Name + ' ' + c.Surname AS Customer,
                sel.Name + ' ' + sel.Surname AS Seller,
                s.Amount,
                s.SaleDate
            FROM Sales s
            JOIN Customers c ON s.CustomerId = c.Id
            JOIN Sellers sel ON s.SellerId = sel.Id
            WHERE c.Name = @name AND c.Surname = @surname
            ORDER BY s.SaleDate DESC, s.Id DESC;";

        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
        command.Parameters.Add("@surname", SqlDbType.NVarChar, 100).Value = surname;

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            Console.WriteLine("\n[Знайдено останню покупку]");
            Console.WriteLine($"ID продажу:    {reader.GetInt32(0)}");
            Console.WriteLine($"Покупець:      {reader.GetString(1)}");
            Console.WriteLine($"Продавець:     {reader.GetString(2)}");
            Console.WriteLine($"Сума:          {reader.GetDecimal(3):F2} грн");
            Console.WriteLine($"Дата покупки:  {reader.GetDateTime(4):yyyy-MM-dd}");
        }
        else
        {
            Console.WriteLine($"\nПокупок для клієнта '{name} {surname}' не знайдено або клієнта немає в базі.");
        }
    }

    private static void DeletePersonById()
    {
        Console.WriteLine("--- Видалення особи з бази ---");
        Console.WriteLine("1. Видалити покупця");
        Console.WriteLine("2. Видалити продавця");
        Console.Write("Оберіть категорію (1 або 2): ");
        string type = Console.ReadLine()?.Trim() ?? "";

        if (type != "1" && type != "2")
        {
            Console.WriteLine("Невірний вибір.");
            return;
        }

        bool isCustomer = type == "1";
        if (isCustomer)
        {
            PrintCustomersList();
        }
        else
        {
            PrintSellersList();
        }

        int id = ReadInt("Введіть ID для видалення: ", min: 1);

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string tableName = isCustomer ? "Customers" : "Sellers";
        string role = isCustomer ? "покупця" : "продавця";

        string query = $"DELETE FROM [{tableName}] WHERE Id = @id";

        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        int rowsAffected = command.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            Console.WriteLine($"\nУспішно видалено {role} з ID = {id} (та пов'язані з ним продажі).");
        }
        else
        {
            Console.WriteLine($"\nЗапис з ID = {id} не знайдено в таблиці {tableName}.");
        }
    }

    private static void ShowTopSeller()
    {
        Console.WriteLine("--- Найуспішніший продавець ---");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
            SELECT TOP 1 WITH TIES
                sel.Id,
                sel.Name + ' ' + sel.Surname AS SellerName,
                SUM(s.Amount) AS TotalSales,
                COUNT(s.Id) AS SalesCount
            FROM Sellers sel
            JOIN Sales s ON sel.Id = s.SellerId
            GROUP BY sel.Id, sel.Name, sel.Surname
            ORDER BY TotalSales DESC;";

        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("Дані про продажі відсутні.");
            return;
        }

        Console.WriteLine("\nПродавець з найбільшою сумою продажів:\n");
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            decimal total = reader.GetDecimal(2);
            int count = reader.GetInt32(3);

            Console.WriteLine($"ID:                    {id}");
            Console.WriteLine($"Продавець:             {name}");
            Console.WriteLine($"Загальна сума продаж:  {total:F2} грн");
            Console.WriteLine($"Кількість угод:        {count}");
            Console.WriteLine(new string('-', 40));
        }
    }

    private static void PrintCustomersList()
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Id, Name, Surname FROM Customers ORDER BY Id", conn);
        using var r = cmd.ExecuteReader();

        Console.WriteLine("\n[Список покупців]");
        while (r.Read())
        {
            Console.WriteLine($"  ID {r.GetInt32(0)}: {r.GetString(1)} {r.GetString(2)}");
        }
        Console.WriteLine();
    }

    private static void PrintSellersList()
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Id, Name, Surname FROM Sellers ORDER BY Id", conn);
        using var r = cmd.ExecuteReader();

        Console.WriteLine("\n[Список продавців]");
        while (r.Read())
        {
            Console.WriteLine($"  ID {r.GetInt32(0)}: {r.GetString(1)} {r.GetString(2)}");
        }
        Console.WriteLine();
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
            if (int.TryParse(Console.ReadLine(), out int result) && result >= min && result <= max)
            {
                return result;
            }
            Console.WriteLine($"Введіть ціле число від {min} до {max}.");
        }
    }

    private static decimal ReadDecimal(string prompt, decimal min = 0)
    {
        while (true)
        {
            Console.Write(prompt);
            string? raw = Console.ReadLine()?.Replace(',', '.');
            if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result) && result >= min)
            {
                return result;
            }
            Console.WriteLine($"Введіть додатне число (не менше {min}).");
        }
    }

    private static DateTime ReadDate(string prompt, bool allowToday = false)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (allowToday && string.IsNullOrEmpty(input))
            {
                return DateTime.Today;
            }

            if (DateTime.TryParse(input, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Невірний формат дати. Приклад: 2026-11-29 або 29.11.2026");
        }
    }
}
