namespace dz;

public interface ILibraryRepository
{
    void AddBook(string title, int year, List<int> authorIds);
    int GetVisitorsCount();
    List<string> GetDebtors();
    List<string> GetAuthorsByBookId(int bookId);
    List<(int Id, string Title, int Year)> GetAvailableBooks();
    List<(int Id, string Title, DateTime BorrowDate)> GetBooksBorrowedByVisitor(int visitorId);
    void ClearAllDebts();
    List<(int Id, string FullName)> GetAllAuthors();
    List<(int Id, string Title)> GetAllBooks();
    List<(int Id, string FullName)> GetAllVisitors();
    void AddAuthor(string name, string surname);
    void AddVisitor(string name, string surname);
    void BorrowBook(int bookId, int visitorId);
}
