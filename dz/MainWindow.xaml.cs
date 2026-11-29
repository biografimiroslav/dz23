using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace dz;

public partial class MainWindow : Window
{
    private readonly FactorialService _factorialService;
    private readonly ObservableCollection<FactorialResult> _results;
    private int _testClickCount;
    private int _runningTasksCount;

    public MainWindow()
    {
        InitializeComponent();
        _factorialService = new FactorialService();
        _results = new ObservableCollection<FactorialResult>();
        lstResults.ItemsSource = _results;
    }

    private async void BtnCalculate_Click(object sender, RoutedEventArgs e)
    {
        string input = txtNumber.Text.Trim();

        if (!int.TryParse(input, out int number))
        {
            MessageBox.Show("Будь ласка, введіть коректне ціле число.", "Помилка введення", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNumber.Focus();
            return;
        }

        if (number < 0)
        {
            MessageBox.Show("Факторіал визначений лише для невід'ємних чисел (n >= 0).", "Помилка введення", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNumber.Focus();
            return;
        }

        if (number > 5000)
        {
            MessageBox.Show("Для безпеки обчислень максимальне дозволене число — 5000.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        int delay = (int)sliderDelay.Value;

        _runningTasksCount++;
        progressBar.Visibility = Visibility.Visible;
        txtStatus.Text = $"Обчислюється {number}! (активних завдань: {_runningTasksCount})...";

        try
        {
            FactorialResult result = await _factorialService.CalculateFactorialAsync(number, delay);
            _results.Insert(0, result);
            txtCount.Text = $"Всього записів: {_results.Count}";
            txtStatus.Text = $"Успішно обчислено {number}! за {result.ElapsedMilliseconds} мс";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка при обчисленні: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            txtStatus.Text = "Помилка під час обчислення";
        }
        finally
        {
            _runningTasksCount--;
            if (_runningTasksCount <= 0)
            {
                _runningTasksCount = 0;
                progressBar.Visibility = Visibility.Collapsed;
            }
        }
    }

    private void BtnTestUi_Click(object sender, RoutedEventArgs e)
    {
        _testClickCount++;
        btnTestUi.Content = $"Перевірка UI (кліків: {_testClickCount})";
    }

    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        _results.Clear();
        txtCount.Text = "Всього записів: 0";
        txtStatus.Text = "Список очищено";
    }

    private void SliderDelay_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (txtDelayLabel != null)
        {
            txtDelayLabel.Text = $"{(int)e.NewValue} мс";
        }
    }

    private void TxtNumber_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnCalculate_Click(sender, e);
        }
    }
}
