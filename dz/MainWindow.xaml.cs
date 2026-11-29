using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace dz;

public partial class MainWindow : Window
{
    private readonly DirectoryCopier _copier;
    private CancellationTokenSource? _cancellationTokenSource;

    public MainWindow()
    {
        InitializeComponent();
        _copier = new DirectoryCopier();
    }

    private void BtnBrowseSource_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Виберіть вихідну директорію"
        };

        if (dialog.ShowDialog() == true)
        {
            txtSourcePath.Text = dialog.FolderName;
        }
    }

    private void BtnBrowseTarget_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Виберіть директорію призначення"
        };

        if (dialog.ShowDialog() == true)
        {
            txtTargetPath.Text = dialog.FolderName;
        }
    }

    private async void BtnStart_Click(object sender, RoutedEventArgs e)
    {
        string sourceDir = txtSourcePath.Text.Trim();
        string targetDir = txtTargetPath.Text.Trim();

        if (string.IsNullOrWhiteSpace(sourceDir) || !Directory.Exists(sourceDir))
        {
            MessageBox.Show("Будь ласка, вкажіть існуючу вихідну директорію.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtSourcePath.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(targetDir))
        {
            MessageBox.Show("Будь ласка, вкажіть директорію для копіювання.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtTargetPath.Focus();
            return;
        }

        string fullSource = Path.GetFullPath(sourceDir);
        string fullTarget = Path.GetFullPath(targetDir);

        if (string.Equals(fullSource, fullTarget, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Цільова директорія не може збігатися з вихідною.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (fullTarget.StartsWith(fullSource + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Цільова директорія не може знаходитися всередині вихідної директорії.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        btnStart.IsEnabled = false;
        btnCancel.IsEnabled = true;
        btnBrowseSource.IsEnabled = false;
        btnBrowseTarget.IsEnabled = false;
        txtSourcePath.IsEnabled = false;
        txtTargetPath.IsEnabled = false;

        progressBar.Value = 0;
        txtPercentage.Text = "0%";
        txtStatus.Text = "Копіювання...";

        AddLog($"Старт копіювання: \"{fullSource}\" -> \"{fullTarget}\"");

        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        var progress = new Progress<CopyProgressInfo>(info =>
        {
            progressBar.Value = info.Percentage;
            txtPercentage.Text = $"{info.Percentage:0.#}%";
            txtCurrentFile.Text = $"Файл: {info.CurrentFileName}";
            txtFilesCount.Text = $"Файли: {info.CopiedFiles} / {info.TotalFiles}";
            txtBytesCount.Text = $"Розмір: {FormatBytes(info.CopiedBytes)} / {FormatBytes(info.TotalBytes)}";
        });

        try
        {
            await _copier.CopyDirectoryAsync(fullSource, fullTarget, progress, cancellationToken);
            txtStatus.Text = "Копіювання завершено успішно!";
            AddLog("Копіювання завершено успішно.");
            MessageBox.Show("Усі файли успішно скопійовано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (OperationCanceledException)
        {
            txtStatus.Text = "Копіювання скасовано";
            AddLog("Копіювання було скасовано користувачем.");
            MessageBox.Show("Процес копіювання було зупинено користувачем.", "Скасовано", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            txtStatus.Text = "Помилка копіювання";
            AddLog($"Помилка: {ex.Message}");
            MessageBox.Show($"Виникла помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;

            btnStart.IsEnabled = true;
            btnCancel.IsEnabled = false;
            btnBrowseSource.IsEnabled = true;
            btnBrowseTarget.IsEnabled = true;
            txtSourcePath.IsEnabled = true;
            txtTargetPath.IsEnabled = true;
        }
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
        {
            txtStatus.Text = "Скасування операції...";
            _cancellationTokenSource.Cancel();
        }
    }

    private void BtnClearLog_Click(object sender, RoutedEventArgs e)
    {
        lstLog.Items.Clear();
    }

    private void AddLog(string message)
    {
        lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
        if (lstLog.Items.Count > 0)
        {
            lstLog.ScrollIntoView(lstLog.Items[^1]);
        }
    }

    private static string FormatBytes(long bytes)
    {
        string[] suffixes = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
        int index = 0;
        double size = bytes;

        while (size >= 1024 && index < suffixes.Length - 1)
        {
            index++;
            size /= 1024;
        }

        return $"{size:0.##} {suffixes[index]}";
    }
}
