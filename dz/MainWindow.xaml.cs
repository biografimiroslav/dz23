using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace dz;

public partial class MainWindow : Window
{
    private readonly TcpChatClient _chatClient;
    private readonly ObservableCollection<ChatMessageItem> _messages;
    private string _currentUserName = string.Empty;

    public MainWindow()
    {
        InitializeComponent();
        _chatClient = new TcpChatClient();
        _messages = new ObservableCollection<ChatMessageItem>();
        lstMessages.ItemsSource = _messages;

        _chatClient.MessageReceived += OnMessageReceived;
        _chatClient.Disconnected += OnServerDisconnected;
    }

    private async void BtnConnect_Click(object sender, RoutedEventArgs e)
    {
        string name = txtUserName.Text.Trim();
        string ip = txtServerIp.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowLoginError("Будь ласка, введіть своє ім'я.");
            txtUserName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(ip))
        {
            ShowLoginError("Будь ласка, введіть IP адресу сервера.");
            txtServerIp.Focus();
            return;
        }

        if (!int.TryParse(txtServerPort.Text.Trim(), out int port))
        {
            ShowLoginError("Некоректний номер порту сервера.");
            txtServerPort.Focus();
            return;
        }

        btnConnect.IsEnabled = false;
        loginErrorBorder.Visibility = Visibility.Collapsed;

        var result = await _chatClient.ConnectAsync(ip, port, name);

        if (result.Success)
        {
            _currentUserName = name;
            txtCurrentUserHeader.Text = _currentUserName;
            txtAvatarLetter.Text = _currentUserName.Length > 0 ? _currentUserName[0].ToString().ToUpper() : "U";
            txtParticipantsCount.Text = $"Учасників: 1 / {result.MaxParticipants}";

            _messages.Clear();
            loginPanel.Visibility = Visibility.Collapsed;
            chatPanel.Visibility = Visibility.Visible;
            txtMessageInput.Focus();
        }
        else
        {
            ShowLoginError(result.Message);
        }

        btnConnect.IsEnabled = true;
    }

    private async void BtnSendMessage_Click(object sender, RoutedEventArgs e)
    {
        string text = txtMessageInput.Text.Trim();

        if (string.IsNullOrWhiteSpace(text))
        {
            txtMessageWarning.Visibility = Visibility.Visible;
            txtMessageInput.BorderBrush = Brushes.Red;
            txtMessageInput.Focus();
            return;
        }

        txtMessageWarning.Visibility = Visibility.Collapsed;
        txtMessageInput.BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
        txtMessageInput.Clear();

        await _chatClient.SendMessageAsync(text);
    }

    private async void BtnLeaveChat_Click(object sender, RoutedEventArgs e)
    {
        var confirm = MessageBox.Show("Ви дійсно бажаєте покинути бесіду?", "Вихід", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes)
        {
            return;
        }

        await _chatClient.DisconnectAsync();
        ReturnToLogin("Ви покинули бесіду.");
    }

    private void OnMessageReceived(ChatMessageItem item)
    {
        Dispatcher.Invoke(() =>
        {
            _messages.Add(item);
            if (item.ActiveCount > 0 && item.MaxCount > 0)
            {
                txtParticipantsCount.Text = $"Учасників: {item.ActiveCount} / {item.MaxCount}";
            }
            messagesScrollViewer.ScrollToEnd();
        });
    }

    private void OnServerDisconnected()
    {
        Dispatcher.Invoke(() =>
        {
            if (chatPanel.Visibility == Visibility.Visible)
            {
                ReturnToLogin("З'єднання з сервером було розірвано.");
            }
        });
    }

    private void ReturnToLogin(string notice)
    {
        chatPanel.Visibility = Visibility.Collapsed;
        loginPanel.Visibility = Visibility.Visible;
        _messages.Clear();
        txtMessageWarning.Visibility = Visibility.Collapsed;
        txtMessageInput.Clear();

        if (!string.IsNullOrEmpty(notice))
        {
            ShowLoginError(notice);
        }

        txtUserName.Focus();
    }

    private void ShowLoginError(string error)
    {
        txtLoginError.Text = error;
        loginErrorBorder.Visibility = Visibility.Visible;
    }

    private void TxtUserName_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnConnect_Click(sender, e);
        }
    }

    private void TxtMessageInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnSendMessage_Click(sender, e);
        }
    }

    private void TxtMessageInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(txtMessageInput.Text))
        {
            txtMessageWarning.Visibility = Visibility.Collapsed;
            txtMessageInput.BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
        }
    }

    private async void Window_Closing(object sender, CancelEventArgs e)
    {
        await _chatClient.DisconnectAsync();
    }
}
