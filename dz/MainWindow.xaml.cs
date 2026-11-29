using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace dz;

public partial class MainWindow : Window
{
    private readonly LibraryDbContext _context;
    private readonly LibraryService _libraryService;
    private bool _isInitialized;

    public MainWindow()
    {
        InitializeComponent();
        _context = new LibraryDbContext();
        _libraryService = new LibraryService(_context);
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        progressBar.Visibility = Visibility.Visible;
        txtStatus.Text = "Ініціалізація бази даних...";

        try
        {
            await _context.InitializeDatabaseAsync();

            txtStatus.Text = "Завантаження списку авторів...";
            var authors = await _libraryService.GetAuthorsAsync();

            var authorList = new List<Author>
            {
                new Author { Id = 0, FirstName = "Всі", LastName = "автори" }
            };
            authorList.AddRange(authors);

            cmbAuthors.ItemsSource = authorList;
            cmbAuthors.SelectedIndex = 0;

            _isInitialized = true;
            await LoadBooksAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка ініціалізації: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            txtStatus.Text = "Помилка завантаження бази даних";
        }
        finally
        {
            progressBar.Visibility = Visibility.Collapsed;
        }
    }

    private async Task LoadBooksAsync()
    {
        if (!_isInitialized)
        {
            return;
        }

        int? authorId = null;
        if (cmbAuthors.SelectedItem is Author selectedAuthor && selectedAuthor.Id > 0)
        {
            authorId = selectedAuthor.Id;
        }

        string query = txtSearch.Text.Trim();

        if (query.Length > 0 && query.Length < 3)
        {
            txtStatus.Text = "Введіть щонайменше 3 символи для пошуку по назві";
            return;
        }

        progressBar.Visibility = Visibility.Visible;
        txtStatus.Text = "Завантаження книг з бази даних...";

        try
        {
            var books = await _libraryService.GetBooksAsync(authorId, query);
            dgBooks.ItemsSource = books;
            txtCount.Text = $"Знайдено книг: {books.Count}";
            txtStatus.Text = string.IsNullOrEmpty(query)
                ? $"Завантажено {books.Count} книг"
                : $"Знайдено {books.Count} книг за запитом \"{query}\"";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка завантаження книг: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            txtStatus.Text = "Помилка виконання запиту";
        }
        finally
        {
            progressBar.Visibility = Visibility.Collapsed;
        }
    }

    private async void CmbAuthors_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        await LoadBooksAsync();
    }

    private async void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        string query = txtSearch.Text.Trim();

        if (query.Length == 0 || query.Length >= 3)
        {
            await LoadBooksAsync();
        }
        else
        {
            txtStatus.Text = "Для пошуку за назвою потрібно ввести мінімум 3 символи";
        }
    }

    private async void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        string query = txtSearch.Text.Trim();

        if (query.Length > 0 && query.Length < 3)
        {
            MessageBox.Show("Пошук виконується за наявності щонайменше 3-х символів.", "Повідомлення", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        await LoadBooksAsync();
    }

    private async void BtnReset_Click(object sender, RoutedEventArgs e)
    {
        txtSearch.Text = string.Empty;
        cmbAuthors.SelectedIndex = 0;
        await LoadBooksAsync();
    }

    private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnSearch_Click(sender, e);
        }
    }

    private void DgBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgBooks.SelectedItem is Book book)
        {
            borderDetails.Visibility = Visibility.Visible;
            txtDetailTitle.Text = book.Title;
            txtDetailMeta.Text = $"Автор: {book.AuthorName} | Жанр: {book.Genre} | Рік: {book.Year} | Сторінок: {book.Pages}";
            txtDetailDescription.Text = string.IsNullOrEmpty(book.Description) ? "Опис відсутній" : book.Description;
        }
        else
        {
            borderDetails.Visibility = Visibility.Collapsed;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _context.Dispose();
    }
}
