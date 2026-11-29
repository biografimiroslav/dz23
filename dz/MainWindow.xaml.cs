using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace dz;

public partial class MainWindow : Window
{
    private readonly TcpClientService _tcpService;
    private readonly ObservableCollection<RegionResult> _history;

    public MainWindow()
    {
        InitializeComponent();
        _tcpService = new TcpClientService();
        _history = new ObservableCollection<RegionResult>();
        dgResults.ItemsSource = _history;
    }

    private async void BtnCheckConnection_Click(object sender, RoutedEventArgs e)
    {
        string ip = txtServerIp.Text.Trim();
        if (!int.TryParse(txtServerPort.Text.Trim(), out int port))
        {
            MessageBox.Show("Некоректний номер порту сервера.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        btnCheckConnection.IsEnabled = false;
        txtConnectionStatus.Text = "Перевірка...";

        bool isConnected = await _tcpService.CheckConnectionAsync(ip, port);

        if (isConnected)
        {
            statusIndicator.Fill = new SolidColorBrush(Color.FromRgb(16, 185, 129));
            txtConnectionStatus.Text = "Сервер: Підключено";
            txtConnectionStatus.Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129));
        }
        else
        {
            statusIndicator.Fill = new SolidColorBrush(Color.FromRgb(239, 68, 68));
            txtConnectionStatus.Text = "Сервер: Недоступний";
            txtConnectionStatus.Foreground = new SolidColorBrush(Color.FromRgb(239, 68, 68));
            MessageBox.Show("Не вдалося встановити з'єднання з TCP сервером.\nПереконайтеся, що консольний сервер запущено.", "Помилка підключення", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        btnCheckConnection.IsEnabled = true;
    }

    private async void BtnSendQuery_Click(object sender, RoutedEventArgs e)
    {
        string query = txtQuery.Text.Trim();

        if (string.IsNullOrWhiteSpace(query))
        {
            MessageBox.Show("Будь ласка, введіть пошуковий запит.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtQuery.Focus();
            return;
        }

        string ip = txtServerIp.Text.Trim();
        if (!int.TryParse(txtServerPort.Text.Trim(), out int port))
        {
            MessageBox.Show("Некоректний порт сервера.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string command = rbByCode.IsChecked == true
            ? $"CODE:{query}"
            : $"REGION:{query}";

        btnSendQuery.IsEnabled = false;
        resultCard.Visibility = Visibility.Collapsed;
        txtErrorNotice.Visibility = Visibility.Collapsed;

        try
        {
            string response = await _tcpService.SendCommandAsync(ip, port, command);
            statusIndicator.Fill = new SolidColorBrush(Color.FromRgb(16, 185, 129));
            txtConnectionStatus.Text = "Сервер: Підключено";
            txtConnectionStatus.Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129));

            ProcessResponse(query, response);
        }
        catch (Exception ex)
        {
            statusIndicator.Fill = new SolidColorBrush(Color.FromRgb(239, 68, 68));
            txtConnectionStatus.Text = "Сервер: Помилка";
            txtConnectionStatus.Foreground = new SolidColorBrush(Color.FromRgb(239, 68, 68));

            txtErrorNotice.Text = $"Помилка підключення: {ex.Message}";
            txtErrorNotice.Visibility = Visibility.Visible;
            MessageBox.Show($"Не вдалося зв'язатися з сервером:\n{ex.Message}\n\nЗапустіть Server.exe перед виконанням запитів.", "Помилка TCP", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            btnSendQuery.IsEnabled = true;
        }
    }

    private void ProcessResponse(string query, string response)
    {
        if (response.StartsWith("FOUND:", StringComparison.OrdinalIgnoreCase))
        {
            string data = response.Substring(6);
            var parts = data.Split('|');

            if (parts.Length >= 3)
            {
                string code = parts[0];
                string region = parts[1];
                string center = parts[2];

                txtResultRegion.Text = region;
                txtResultCenter.Text = $"Адміністративний центр: {center}";
                txtResultCode.Text = code;
                resultCard.Visibility = Visibility.Visible;

                var resultItem = new RegionResult
                {
                    Code = code,
                    Region = region,
                    Center = center,
                    Query = query
                };
                _history.Insert(0, resultItem);
            }
        }
        else if (response.StartsWith("LIST:", StringComparison.OrdinalIgnoreCase))
        {
            string data = response.Substring(5);
            var entries = data.Split(';');

            var listCodes = new List<string>();
            string firstRegion = string.Empty;
            string firstCenter = string.Empty;

            foreach (var entry in entries)
            {
                var parts = entry.Split('|');
                if (parts.Length >= 3)
                {
                    string code = parts[0];
                    string region = parts[1];
                    string center = parts[2];

                    listCodes.Add(code);
                    if (string.IsNullOrEmpty(firstRegion))
                    {
                        firstRegion = region;
                        firstCenter = center;
                    }

                    _history.Insert(0, new RegionResult
                    {
                        Code = code,
                        Region = region,
                        Center = center,
                        Query = query
                    });
                }
            }

            if (listCodes.Count > 0)
            {
                txtResultRegion.Text = firstRegion;
                txtResultCenter.Text = $"Центр: {firstCenter}";
                txtResultCode.Text = string.Join(", ", listCodes);
                resultCard.Visibility = Visibility.Visible;
            }
        }
        else if (response.StartsWith("NOT_FOUND:", StringComparison.OrdinalIgnoreCase))
        {
            string message = response.Substring(10);
            txtErrorNotice.Text = message;
            txtErrorNotice.Visibility = Visibility.Visible;
        }
        else
        {
            txtErrorNotice.Text = response;
            txtErrorNotice.Visibility = Visibility.Visible;
        }
    }

    private async void BtnFetchAll_Click(object sender, RoutedEventArgs e)
    {
        string ip = txtServerIp.Text.Trim();
        if (!int.TryParse(txtServerPort.Text.Trim(), out int port))
        {
            MessageBox.Show("Некоректний порт сервера.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        btnFetchAll.IsEnabled = false;

        try
        {
            string response = await _tcpService.SendCommandAsync(ip, port, "ALL");
            _history.Clear();
            ProcessResponse("Весь список", response);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка: {ex.Message}", "Помилка TCP", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            btnFetchAll.IsEnabled = true;
        }
    }

    private void TxtQuery_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnSendQuery_Click(sender, e);
        }
    }
}
