using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace dz;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer();
        _timer.Tick += (s, e) => RefreshProcesses();
        _timer.Interval = TimeSpan.FromSeconds(2);
        _timer.Start();

        Loaded += (s, e) => RefreshProcesses();
    }

    private void RefreshProcesses()
    {
        int? selectedId = (GridProcesses.SelectedItem as ProcessItem)?.Id;

        var processList = new List<ProcessItem>();
        var processes = Process.GetProcesses();

        foreach (var p in processes)
        {
            try
            {
                processList.Add(ProcessItem.FromProcess(p));
            }
            catch
            {
            }
        }

        processList = processList.OrderBy(p => p.Name).ToList();

        GridProcesses.ItemsSource = processList;

        if (selectedId.HasValue)
        {
            var item = processList.FirstOrDefault(p => p.Id == selectedId.Value);
            if (item != null)
            {
                GridProcesses.SelectedItem = item;
            }
        }

        TxtStatusInfo.Text = $"Всього процесів: {processList.Count} | Останнє оновлення: {DateTime.Now:HH:mm:ss}";
    }

    private void OnIntervalChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CmbInterval.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int seconds))
        {
            if (seconds > 0)
            {
                _timer.Interval = TimeSpan.FromSeconds(seconds);
                if (!_timer.IsEnabled)
                {
                    _timer.Start();
                }
            }
            else
            {
                _timer.Stop();
            }
        }
    }

    private void OnRefreshClick(object sender, RoutedEventArgs e)
    {
        RefreshProcesses();
    }

    private void OnKillClick(object sender, RoutedEventArgs e)
    {
        if (GridProcesses.SelectedItem is not ProcessItem selected)
        {
            MessageBox.Show("Будь ласка, оберіть процес зі списку.", "Повідомлення", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = MessageBox.Show(
            $"Ви дійсно бажаєте завершити процес '{selected.Name}' (PID: {selected.Id})?",
            "Підтвердження завершення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                var p = Process.GetProcessById(selected.Id);
                p.Kill();
                MessageBox.Show($"Процес '{selected.Name}' успішно завершено.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося завершити процес: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void OnShowDetailClick(object sender, RoutedEventArgs e)
    {
        ShowSelectedDetail();
    }

    private void OnGridDoubleClick(object sender, MouseButtonEventArgs e)
    {
        ShowSelectedDetail();
    }

    private void ShowSelectedDetail()
    {
        if (GridProcesses.SelectedItem is ProcessItem selected)
        {
            var detailWindow = new ProcessDetailWindow(selected)
            {
                Owner = this
            };
            detailWindow.ShowDialog();
        }
        else
        {
            MessageBox.Show("Оберіть процес для перегляду деталей.", "Повідомлення", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void OnGoClick(object sender, RoutedEventArgs e)
    {
        string path = TxtProcessPath.Text.Trim();
        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show("Введіть назву або шлях до файлу програми.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo(path)
            {
                UseShellExecute = true
            };
            Process.Start(startInfo);
            RefreshProcesses();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не вдалося запустити процес '{path}':\n{ex.Message}", "Помилка запуску", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
