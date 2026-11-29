using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace dz;

public partial class MainWindow : Window
{
    private readonly FileSearchService _searchService;
    private CancellationTokenSource? _cancellationTokenSource;
    private List<SearchResultItem> _lastResults;

    public MainWindow()
    {
        InitializeComponent();
        _searchService = new FileSearchService();
        _lastResults = new List<SearchResultItem>();
    }

    private void BtnBrowseDirectory_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Виберіть директорію для пошуку"
        };

        if (dialog.ShowDialog() == true)
        {
            txtDirectoryPath.Text = dialog.FolderName;
        }
    }

    private async void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        string directoryPath = txtDirectoryPath.Text.Trim();
        string searchWord = txtSearchWord.Text.Trim();

        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            MessageBox.Show("Будь ласка, вкажіть дійсну директорію для пошуку.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtDirectoryPath.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(searchWord))
        {
            MessageBox.Show("Будь ласка, введіть слово для пошуку.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtSearchWord.Focus();
            return;
        }

        bool matchCase = chkMatchCase.IsChecked == true;
        bool onlyMatches = chkOnlyMatches.IsChecked == true;

        btnSearch.IsEnabled = false;
        btnCancel.IsEnabled = true;
        btnSaveReport.IsEnabled = false;
        btnBrowseDirectory.IsEnabled = false;
        txtDirectoryPath.IsEnabled = false;
        txtSearchWord.IsEnabled = false;

        progressBar.Value = 0;
        txtPercentage.Text = "0%";
        txtStatus.Text = "Пошук...";
        txtReportView.Text = "Виконується сканування файлів...";
        dgResults.ItemsSource = null;

        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        var progress = new Progress<SearchProgressInfo>(info =>
        {
            progressBar.Value = info.Percentage;
            txtPercentage.Text = $"{info.Percentage:0.#}%";
            txtCurrentFile.Text = $"Поточний файл: {info.CurrentFileName}";
            txtFilesStats.Text = $"Оброблено файлів: {info.ProcessedFiles} / {info.TotalFiles}";
            txtMatchesStats.Text = $"Знайдено файлів зі збігами: {info.MatchesCount}";
        });

        try
        {
            _lastResults = await _searchService.SearchAsync(
                directoryPath,
                searchWord,
                matchCase,
                onlyMatches,
                progress,
                cancellationToken);

            DisplayResults(searchWord, directoryPath);
            txtStatus.Text = "Пошук завершено успішно";
            btnSaveReport.IsEnabled = _lastResults.Count > 0;
        }
        catch (OperationCanceledException)
        {
            txtStatus.Text = "Пошук скасовано";
            txtReportView.Text = "Операцію пошуку було скасовано користувачем.";
        }
        catch (Exception ex)
        {
            txtStatus.Text = "Помилка під час пошуку";
            txtReportView.Text = $"Помилка: {ex.Message}";
            MessageBox.Show($"Виникла помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;

            btnSearch.IsEnabled = true;
            btnCancel.IsEnabled = false;
            btnBrowseDirectory.IsEnabled = true;
            txtDirectoryPath.IsEnabled = true;
            txtSearchWord.IsEnabled = true;
        }
    }

    private void DisplayResults(string searchWord, string directoryPath)
    {
        dgResults.ItemsSource = _lastResults;

        var sb = new StringBuilder();
        sb.AppendLine($"ЗВІТ ПОШУКУ СЛОВА: \"{searchWord}\"");
        sb.AppendLine($"Директорія: {directoryPath}");
        sb.AppendLine($"Дата та час: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine($"Всього знайдено файлів: {_lastResults.Count}");
        sb.AppendLine(new string('=', 60));
        sb.AppendLine();

        if (_lastResults.Count == 0)
        {
            sb.AppendLine("Файлів зі збігами не знайдено.");
        }
        else
        {
            for (int i = 0; i < _lastResults.Count; i++)
            {
                var item = _lastResults[i];
                sb.AppendLine($"Назва файлу: {item.FileName}");
                sb.AppendLine($"Шлях до файлу: {item.FilePath}");
                sb.AppendLine($"Кількість входження слова: {item.OccurrencesCount}");
                sb.AppendLine(new string('-', 40));
            }
        }

        txtReportView.Text = sb.ToString();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
        {
            txtStatus.Text = "Скасування пошуку...";
            _cancellationTokenSource.Cancel();
        }
    }

    private async void BtnSaveReport_Click(object sender, RoutedEventArgs e)
    {
        if (_lastResults.Count == 0 && string.IsNullOrWhiteSpace(txtReportView.Text))
        {
            MessageBox.Show("Немає даних для збереження.", "Повідомлення", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var saveDialog = new SaveFileDialog
        {
            Title = "Зберегти звіт у файл",
            Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*",
            FileName = $"SearchReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (saveDialog.ShowDialog() == true)
        {
            try
            {
                await File.WriteAllTextAsync(saveDialog.FileName, txtReportView.Text, Encoding.UTF8);
                MessageBox.Show("Звіт успішно збережено у файл!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження файлу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void TxtSearchWord_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnSearch_Click(sender, e);
        }
    }
}
