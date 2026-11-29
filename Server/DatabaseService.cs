using Microsoft.Data.Sqlite;

namespace Server;

public class DatabaseService
{
    private const string ConnectionString = "Data Source=car_regions.db";

    public async Task InitializeAsync()
    {
        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();

        string createTableSql = @"
            CREATE TABLE IF NOT EXISTS RegionCodes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Code TEXT NOT NULL UNIQUE,
                RegionName TEXT NOT NULL,
                Center TEXT NOT NULL
            );";

        await using (var command = new SqliteCommand(createTableSql, connection))
        {
            await command.ExecuteNonQueryAsync();
        }

        string checkCountSql = "SELECT COUNT(*) FROM RegionCodes;";
        await using (var countCommand = new SqliteCommand(checkCountSql, connection))
        {
            long count = (long)(await countCommand.ExecuteScalarAsync() ?? 0);
            if (count > 0)
            {
                return;
            }
        }

        var regionsData = new (string Code, string Region, string Center)[]
        {
            ("AA", "м. Київ", "Київ"),
            ("KA", "м. Київ", "Київ"),
            ("AI", "Київська область", "Київ"),
            ("KI", "Київська область", "Київ"),
            ("AB", "Вінницька область", "Вінниця"),
            ("KB", "Вінницька область", "Вінниця"),
            ("AC", "Волинська область", "Луцьк"),
            ("KC", "Волинська область", "Луцьк"),
            ("AE", "Дніпропетровська область", "Дніпро"),
            ("KE", "Дніпропетровська область", "Дніпро"),
            ("AH", "Донецька область", "Донецьк"),
            ("KH", "Донецька область", "Донецьк"),
            ("AM", "Житомирська область", "Житомир"),
            ("KM", "Житомирська область", "Житомир"),
            ("AO", "Закарпатська область", "Ужгород"),
            ("KO", "Закарпатська область", "Ужгород"),
            ("AP", "Запорізька область", "Запоріжжя"),
            ("KP", "Запорізька область", "Запоріжжя"),
            ("AT", "Івано-Франківська область", "Івано-Франківськ"),
            ("KT", "Івано-Франківська область", "Івано-Франківськ"),
            ("BA", "Кіровоградська область", "Кропивницький"),
            ("HA", "Кіровоградська область", "Кропивницький"),
            ("BB", "Луганська область", "Луганськ"),
            ("HB", "Луганська область", "Луганськ"),
            ("BC", "Львівська область", "Львів"),
            ("HC", "Львівська область", "Львів"),
            ("BE", "Миколаївська область", "Миколаїв"),
            ("HE", "Миколаївська область", "Миколаїв"),
            ("BH", "Одеська область", "Одеса"),
            ("HH", "Одеська область", "Одеса"),
            ("BI", "Полтавська область", "Полтава"),
            ("HI", "Полтавська область", "Полтава"),
            ("BK", "Рівненська область", "Рівне"),
            ("HK", "Рівненська область", "Рівне"),
            ("BM", "Сумська область", "Суми"),
            ("HM", "Сумська область", "Суми"),
            ("BO", "Тернопільська область", "Тернопіль"),
            ("HO", "Тернопільська область", "Тернопіль"),
            ("BT", "Херсонська область", "Херсон"),
            ("HT", "Херсонська область", "Херсон"),
            ("BX", "Хмельницька область", "Хмельницький"),
            ("HX", "Хмельницька область", "Хмельницький"),
            ("CA", "Черкаська область", "Черкаси"),
            ("IA", "Черкаська область", "Черкаси"),
            ("CB", "Чернігівська область", "Чернігів"),
            ("IB", "Чернігівська область", "Чернігів"),
            ("CE", "Чернівецька область", "Чернівці"),
            ("IE", "Чернівецька область", "Чернівці"),
            ("CH", "Автономна Республіка Крим", "Сімферополь"),
            ("IH", "Автономна Республіка Крим", "Сімферополь"),
            ("AK", "м. Севастополь", "Севастополь"),
            ("KK", "м. Севастополь", "Севастополь")
        };

        await using var transaction = connection.BeginTransaction();
        string insertSql = "INSERT INTO RegionCodes (Code, RegionName, Center) VALUES (@code, @region, @center);";

        foreach (var item in regionsData)
        {
            await using var insertCommand = new SqliteCommand(insertSql, connection, transaction);
            insertCommand.Parameters.AddWithValue("@code", item.Code);
            insertCommand.Parameters.AddWithValue("@region", item.Region);
            insertCommand.Parameters.AddWithValue("@center", item.Center);
            await insertCommand.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    public async Task<(string Code, string Region, string Center)?> FindByCodeAsync(string code)
    {
        string normalized = code.Trim().ToUpper();

        if (normalized.Length > 2)
        {
            normalized = normalized.Substring(0, 2);
        }

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();

        string sql = "SELECT Code, RegionName, Center FROM RegionCodes WHERE Code = @code LIMIT 1;";
        await using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@code", normalized);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return (
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2)
            );
        }

        return null;
    }

    public async Task<List<(string Code, string Region, string Center)>> FindByRegionAsync(string regionQuery)
    {
        var results = new List<(string Code, string Region, string Center)>();
        string normalized = $"%{regionQuery.Trim()}%";

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();

        string sql = "SELECT Code, RegionName, Center FROM RegionCodes WHERE RegionName LIKE @query OR Center LIKE @query ORDER BY RegionName, Code;";
        await using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@query", normalized);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add((
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2)
            ));
        }

        return results;
    }

    public async Task<List<(string Code, string Region, string Center)>> GetAllAsync()
    {
        var results = new List<(string Code, string Region, string Center)>();

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();

        string sql = "SELECT Code, RegionName, Center FROM RegionCodes ORDER BY RegionName, Code;";
        await using var command = new SqliteCommand(sql, connection);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add((
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2)
            ));
        }

        return results;
    }
}
