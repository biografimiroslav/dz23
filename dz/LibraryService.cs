using Microsoft.EntityFrameworkCore;

namespace dz;

public class LibraryService
{
    private readonly LibraryDbContext _context;

    public LibraryService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await _context.Authors
            .AsNoTracking()
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksAsync(int? authorId, string? titleQuery)
    {
        IQueryable<Book> query = _context.Books
            .Include(b => b.Author)
            .AsNoTracking();

        if (authorId.HasValue && authorId.Value > 0)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(titleQuery) && titleQuery.Trim().Length >= 3)
        {
            string lowerQuery = titleQuery.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(lowerQuery));
        }

        return await query
            .OrderBy(b => b.Title)
            .ToListAsync();
    }
}
