using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace dz;

public partial class MainWindow : Window
{
    private TextReport? _lastReport;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnAnalyzeClick(object sender, RoutedEventArgs e)
    {
        string text = TxtInput.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show("Будь ласка, введіть або завантажте текст для аналізу.", "Повідомлення", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        BtnAnalyze.IsEnabled = false;
        TxtStatus.Text = "Виконується асинхронний аналіз тексту (обчислення за допомогою завдань Task)...";

        try
        {
            var report = await TextAnalyzer.AnalyzeAsync(text);
            _lastReport = report;

            bool showOnScreen = RbScreen.IsChecked == true || RbBoth.IsChecked == true;
            bool saveToFile = RbFile.IsChecked == true || RbBoth.IsChecked == true;

            if (showOnScreen)
            {
                DisplayReportOnScreen(report);
            }
            else
            {
                TxtReportDetails.Text = "Звіт збережено безпосередньо у файл згідно з обраною опцією.";
            }

            if (saveToFile)
            {
                SaveReportToFile(report);
            }

            TxtStatus.Text = $"Аналіз успішно завершено о {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка під час аналізу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            TxtStatus.Text = "Сталася помилка при аналізі.";
        }
        finally
        {
            BtnAnalyze.IsEnabled = true;
        }
    }

    private void DisplayReportOnScreen(TextReport report)
    {
        TxtMetricSentences.Text = report.TotalSentences.ToString();
        TxtMetricChars.Text = $"{report.TotalCharacters} (б/п: {report.CharactersWithoutSpaces})";
        TxtMetricWords.Text = report.TotalWords.ToString();
        TxtMetricQuestions.Text = report.QuestionSentences.ToString();
        TxtMetricExclamations.Text = report.ExclamationSentences.ToString();

        TxtReportDetails.Text = report.ToFormattedString();
    }

    private void OnSaveToFileClick(object sender, RoutedEventArgs e)
    {
        if (_lastReport == null)
        {
            MessageBox.Show("Спочатку виконайте аналіз тексту.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        SaveReportToFile(_lastReport);
    }

    private void SaveReportToFile(TextReport report)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Збереження звіту аналізу тексту",
            Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*",
            FileName = $"Звіт_аналізу_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                File.WriteAllText(dialog.FileName, report.ToFormattedString());
                MessageBox.Show($"Звіт успішно збережено у файл:\n{dialog.FileName}", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося зберегти файл: {ex.Message}", "Помилка збереження", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void OnOpenFileClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Оберіть текстовий файл для аналізу",
            Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                string text = File.ReadAllText(dialog.FileName);
                TxtInput.Text = text;
                TxtStatus.Text = $"Завантажено файл: {Path.GetFileName(dialog.FileName)} ({text.Length} симв.)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка читання файлу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void OnInsertSampleClick(object sender, RoutedEventArgs e)
    {
        TxtInput.Text = "Київ — столиця та найбільше місто України! Чи знали ви, що засноване воно ще у V столітті? " +
                        "Місто розташоване на мальовничих берегах річки Дніпро. Яка дивовижна історія у нашої держави! " +
                        "Скільки видатних людей народилося та жило тут? Ласкаво просимо до серця України!";
        TxtStatus.Text = "Вставлено демонстраційний приклад тексту.";
    }

    private void OnClearClick(object sender, RoutedEventArgs e)
    {
        TxtInput.Clear();
        TxtReportDetails.Clear();
        TxtMetricSentences.Text = "0";
        TxtMetricChars.Text = "0";
        TxtMetricWords.Text = "0";
        TxtMetricQuestions.Text = "0";
        TxtMetricExclamations.Text = "0";
        _lastReport = null;
        TxtStatus.Text = "Поля очищено.";
    }
}
