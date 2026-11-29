using System.Data;
using Microsoft.Data.Sqlite;

namespace dz;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string dbPath = "users.db")
    {
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string createTableSql = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                Address TEXT NOT NULL,
                Phone TEXT NOT NULL,
                IsAdmin INTEGER NOT NULL DEFAULT 0
            );";

        using (var cmd = new SqliteCommand(createTableSql, conn))
        {
            cmd.ExecuteNonQuery();
        }

        string checkSql = "SELECT COUNT(*) FROM Users;";
        using (var cmd = new SqliteCommand(checkSql, conn))
        {
            long count = (long)(cmd.ExecuteScalar() ?? 0);
            if (count == 0)
            {
                string seedSql = @"
                    INSERT INTO Users (Login, Password, Address, Phone, IsAdmin) VALUES 
                    ('admin', 'admin123', 'вул. Хрещатик, 1, Київ', '+380501112233', 1),
                    ('sysadmin', 'rootpass', 'просп. Науки, 14, Харків', '+380672223344', 1),
                    ('ivan_m', 'ivan2026', 'вул. Соборна, 45, Вінниця', '+380933334455', 0),
                    ('olena_k', 'olenaPass', 'вул. Франка, 12, Львів', '+380984445566', 0),
                    ('petro_b', 'qwerty789', 'вул. Дерибасівська, 5, Одеса', '+380665556677', 0);";

                using var seedCmd = new SqliteCommand(seedSql, conn);
                seedCmd.ExecuteNonQuery();
            }
        }
    }

    public List<User> GetAll(bool onlyAdmins = false)
    {
        var users = new List<User>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string sql = onlyAdmins 
            ? "SELECT Id, Login, Password, Address, Phone, IsAdmin FROM Users WHERE IsAdmin = 1 ORDER BY Id;" 
            : "SELECT Id, Login, Password, Address, Phone, IsAdmin FROM Users ORDER BY Id;";

        using var cmd = new SqliteCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                Address = reader.GetString(3),
                Phone = reader.GetString(4),
                IsAdmin = reader.GetInt32(5) == 1
            });
        }

        return users;
    }

    public User? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string sql = "SELECT Id, Login, Password, Address, Phone, IsAdmin FROM Users WHERE Id = @id;";
        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                Address = reader.GetString(3),
                Phone = reader.GetString(4),
                IsAdmin = reader.GetInt32(5) == 1
            };
        }

        return null;
    }

    public bool IsLoginTaken(string login, int? excludeUserId = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string sql = excludeUserId.HasValue
            ? "SELECT COUNT(*) FROM Users WHERE LOWER(Login) = LOWER(@login) AND Id <> @excludeId;"
            : "SELECT COUNT(*) FROM Users WHERE LOWER(Login) = LOWER(@login);";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login.Trim());

        if (excludeUserId.HasValue)
        {
            cmd.Parameters.AddWithValue("@excludeId", excludeUserId.Value);
        }

        long count = (long)(cmd.ExecuteScalar() ?? 0);
        return count > 0;
    }

    public void Add(User user)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string sql = @"
            INSERT INTO Users (Login, Password, Address, Phone, IsAdmin)
            VALUES (@login, @password, @address, @phone, @isAdmin);
            SELECT last_insert_rowid();";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", user.Login.Trim());
        cmd.Parameters.AddWithValue("@password", user.Password);
        cmd.Parameters.AddWithValue("@address", user.Address.Trim());
        cmd.Parameters.AddWithValue("@phone", user.Phone.Trim());
        cmd.Parameters.AddWithValue("@isAdmin", user.IsAdmin ? 1 : 0);

        user.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(User user)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string sql = @"
            UPDATE Users 
            SET Login = @login, 
                Password = @password, 
                Address = @address, 
                Phone = @phone, 
                IsAdmin = @isAdmin
            WHERE Id = @id;";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", user.Id);
        cmd.Parameters.AddWithValue("@login", user.Login.Trim());
        cmd.Parameters.AddWithValue("@password", user.Password);
        cmd.Parameters.AddWithValue("@address", user.Address.Trim());
        cmd.Parameters.AddWithValue("@phone", user.Phone.Trim());
        cmd.Parameters.AddWithValue("@isAdmin", user.IsAdmin ? 1 : 0);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string sql = "DELETE FROM Users WHERE Id = @id;";
        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
