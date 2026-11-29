using System.Data;
using Microsoft.Data.SqlClient;

namespace dz;

public class LibraryRepository : ILibraryRepository
{
    private readonly string _connectionString;

    public LibraryRepository(string connectionString)
    {
        _connectionString = connectionString;
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            string originalDb = builder.InitialCatalog;

            builder.InitialCatalog = "master";
            using (var masterConn = new SqlConnection(builder.ConnectionString))
            {
                masterConn.Open();
                string checkDbSql = "SELECT database_id FROM sys.databases WHERE name = @dbName";
                using var cmd = new SqlCommand(checkDbSql, masterConn);
                cmd.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = originalDb;
                var result = cmd.ExecuteScalar();

                if (result == null)
                {
                    using var createCmd = new SqlCommand($"CREATE DATABASE [{originalDb}]", masterConn);
                    createCmd.ExecuteNonQuery();
                }
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string ddl = @"
                IF OBJECT_ID('Authors', 'U') IS NULL
                BEGIN
                    CREATE TABLE Authors (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Name nvarchar(100) NOT NULL,
                        Surname nvarchar(100) NOT NULL
                    );
                END;

                IF OBJECT_ID('Books', 'U') IS NULL
                BEGIN
                    CREATE TABLE Books (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Title nvarchar(150) NOT NULL,
                        [Year] int NOT NULL
                    );
                END;

                IF OBJECT_ID('BooksAuthors', 'U') IS NULL
                BEGIN
                    CREATE TABLE BooksAuthors (
                        BookId int NOT NULL FOREIGN KEY REFERENCES Books(Id) ON DELETE CASCADE,
                        AuthorId int NOT NULL FOREIGN KEY REFERENCES Authors(Id) ON DELETE CASCADE,
                        PRIMARY KEY (BookId, AuthorId)
                    );
                END;

                IF OBJECT_ID('Visitors', 'U') IS NULL
                BEGIN
                    CREATE TABLE Visitors (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Name nvarchar(100) NOT NULL,
                        Surname nvarchar(100) NOT NULL,
                        IsDebtor bit NOT NULL DEFAULT 0
                    );
                END;

                IF OBJECT_ID('Loans', 'U') IS NULL
                BEGIN
                    CREATE TABLE Loans (
                        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        BookId int NOT NULL FOREIGN KEY REFERENCES Books(Id) ON DELETE CASCADE,
                        VisitorId int NOT NULL FOREIGN KEY REFERENCES Visitors(Id) ON DELETE CASCADE,
                        BorrowDate date NOT NULL,
                        IsReturned bit NOT NULL DEFAULT 0
                    );
                END;";

                using (var cmd = new SqlCommand(ddl, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string checkCountSql = "SELECT COUNT(*) FROM Books";
                using (var cmd = new SqlCommand(checkCountSql, conn))
                {
                    int count = (int)(cmd.ExecuteScalar() ?? 0);
                    if (count == 0)
                    {
                        string seedSql = @"
                        INSERT INTO Authors (Name, Surname) VALUES 
                        (N'Тарас', N'Шевченко'),
                        (N'Іван', N'Франко'),
                        (N'Леся', N'Українка'),
                        (N'Еріх Марія', N'Ремарк'),
                        (N'Джордж', N'Орвелл');

                        INSERT INTO Books (Title, [Year]) VALUES 
                        (N'Кобзар', 1840),
                        (N'Захар Беркут', 1883),
                        (N'Лісова пісня', 1911),
                        (N'1984', 1949),
                        (N'Три товариші', 1936),
                        (N'Збірка поезій класиків', 2020);

                        INSERT INTO BooksAuthors (BookId, AuthorId) VALUES 
                        (1, 1),
                        (2, 2),
                        (3, 3),
                        (4, 5),
                        (5, 4),
                        (6, 1),
                        (6, 2),
                        (6, 3);

                        INSERT INTO Visitors (Name, Surname, IsDebtor) VALUES 
                        (N'Олександр', N'Коваленко', 1),
                        (N'Марина', N'Бондаренко', 0),
                        (N'Сергій', N'Мельник', 1),
                        (N'Юлія', N'Шевчук', 0);

                        INSERT INTO Loans (BookId, VisitorId, BorrowDate, IsReturned) VALUES 
                        (1, 1, '2026-10-01', 0),
                        (4, 1, '2026-10-15', 0),
                        (5, 3, '2026-09-20', 0),
                        (2, 2, '2026-11-01', 1);";

                        using var seedCmd = new SqlCommand(seedSql, conn);
                        seedCmd.ExecuteNonQuery();
                    }
                }
            }
        }
        catch
        {
        }
    }

    public void AddBook(string title, int year, List<int> authorIds)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var trans = conn.BeginTransaction();
        try
        {
            string bookSql = @"
                INSERT INTO Books (Title, [Year]) 
                VALUES (@title, @year); 
                SELECT SCOPE_IDENTITY();";

            int bookId;
            using (var cmd = new SqlCommand(bookSql, conn, trans))
            {
                cmd.Parameters.Add("@title", SqlDbType.NVarChar, 150).Value = title;
                cmd.Parameters.Add("@year", SqlDbType.Int).Value = year;
                bookId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var authorId in authorIds)
            {
                string linkSql = "INSERT INTO BooksAuthors (BookId, AuthorId) VALUES (@bId, @aId)";
                using var linkCmd = new SqlCommand(linkSql, conn, trans);
                linkCmd.Parameters.Add("@bId", SqlDbType.Int).Value = bookId;
                linkCmd.Parameters.Add("@aId", SqlDbType.Int).Value = authorId;
                linkCmd.ExecuteNonQuery();
            }

            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public int GetVisitorsCount()
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "SELECT COUNT(*) FROM Visitors";
        using var cmd = new SqlCommand(sql, conn);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public List<string> GetDebtors()
    {
        var debtors = new List<string>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "SELECT Id, Name, Surname FROM Visitors WHERE IsDebtor = 1 ORDER BY Surname, Name";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string surname = reader.GetString(2);
            debtors.Add($"ID {id}: {surname} {name}");
        }

        return debtors;
    }

    public List<string> GetAuthorsByBookId(int bookId)
    {
        var authors = new List<string>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = @"
            SELECT a.Name, a.Surname
            FROM Authors a
            JOIN BooksAuthors ba ON a.Id = ba.AuthorId
            WHERE ba.BookId = @bookId
            ORDER BY a.Surname, a.Name";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@bookId", SqlDbType.Int).Value = bookId;
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            string name = reader.GetString(0);
            string surname = reader.GetString(1);
            authors.Add($"{surname} {name}");
        }

        return authors;
    }

    public List<(int Id, string Title, int Year)> GetAvailableBooks()
    {
        var books = new List<(int, string, int)>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = @"
            SELECT b.Id, b.Title, b.[Year]
            FROM Books b
            WHERE b.Id NOT IN (
                SELECT l.BookId 
                FROM Loans l 
                WHERE l.IsReturned = 0
            )
            ORDER BY b.Title";

        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            books.Add((reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2)));
        }

        return books;
    }

    public List<(int Id, string Title, DateTime BorrowDate)> GetBooksBorrowedByVisitor(int visitorId)
    {
        var books = new List<(int, string, DateTime)>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = @"
            SELECT b.Id, b.Title, l.BorrowDate
            FROM Books b
            JOIN Loans l ON b.Id = l.BookId
            WHERE l.VisitorId = @visitorId AND l.IsReturned = 0
            ORDER BY l.BorrowDate";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@visitorId", SqlDbType.Int).Value = visitorId;
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            books.Add((reader.GetInt32(0), reader.GetString(1), reader.GetDateTime(2)));
        }

        return books;
    }

    public void ClearAllDebts()
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            string sqlUpdateDebtors = "UPDATE Visitors SET IsDebtor = 0";
            using (var cmd = new SqlCommand(sqlUpdateDebtors, conn, trans))
            {
                cmd.ExecuteNonQuery();
            }

            string sqlUpdateLoans = "UPDATE Loans SET IsReturned = 1 WHERE IsReturned = 0";
            using (var cmd = new SqlCommand(sqlUpdateLoans, conn, trans))
            {
                cmd.ExecuteNonQuery();
            }

            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public List<(int Id, string FullName)> GetAllAuthors()
    {
        var list = new List<(int, string)>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "SELECT Id, Name, Surname FROM Authors ORDER BY Surname, Name";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add((reader.GetInt32(0), $"{reader.GetString(2)} {reader.GetString(1)}"));
        }
        return list;
    }

    public List<(int Id, string Title)> GetAllBooks()
    {
        var list = new List<(int, string)>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "SELECT Id, Title FROM Books ORDER BY Title";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add((reader.GetInt32(0), reader.GetString(1)));
        }
        return list;
    }

    public List<(int Id, string FullName)> GetAllVisitors()
    {
        var list = new List<(int, string)>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "SELECT Id, Name, Surname FROM Visitors ORDER BY Surname, Name";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add((reader.GetInt32(0), $"{reader.GetString(2)} {reader.GetString(1)}"));
        }
        return list;
    }

    public void AddAuthor(string name, string surname)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "INSERT INTO Authors (Name, Surname) VALUES (@name, @surname)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
        cmd.Parameters.Add("@surname", SqlDbType.NVarChar, 100).Value = surname;
        cmd.ExecuteNonQuery();
    }

    public void AddVisitor(string name, string surname)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "INSERT INTO Visitors (Name, Surname, IsDebtor) VALUES (@name, @surname, 0)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
        cmd.Parameters.Add("@surname", SqlDbType.NVarChar, 100).Value = surname;
        cmd.ExecuteNonQuery();
    }

    public void BorrowBook(int bookId, int visitorId)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        string sql = "INSERT INTO Loans (BookId, VisitorId, BorrowDate, IsReturned) VALUES (@bId, @vId, @date, 0)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@bId", SqlDbType.Int).Value = bookId;
        cmd.Parameters.Add("@vId", SqlDbType.Int).Value = visitorId;
        cmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Today;
        cmd.ExecuteNonQuery();
    }
}
