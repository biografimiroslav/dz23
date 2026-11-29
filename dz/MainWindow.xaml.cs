using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace dz;

public partial class MainWindow : Window
{
    private readonly ChatNetworkService _chatService;
    private readonly ObservableCollection<ChatMessage> _messages;
    private string _currentNickname = string.Empty;

    public MainWindow()
    {
        InitializeComponent();
        _chatService = new ChatNetworkService();
        _messages = new ObservableCollection<ChatMessage>();
        lstMessages.ItemsSource = _messages;

        _chatService.MessageReceived += OnMessageReceived;
    }

    private async void BtnJoinChat_Click(object sender, RoutedEventArgs e)
    {
        string nickname = txtNickname.Text.Trim();

        if (string.IsNullOrWhiteSpace(nickname))
        {
            txtNicknameError.Visibility = Visibility.Visible;
            txtNickname.BorderBrush = Brushes.Red;
            txtNickname.Focus();
            return;
        }

        txtNicknameError.Visibility = Visibility.Collapsed;
        txtNickname.BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
        _currentNickname = nickname;

        txtUserHeader.Text = _currentNickname;
        txtAvatarLetter.Text = _currentNickname.Length > 0 ? _currentNickname[0].ToString().ToUpper() : "U";

        _messages.Clear();

        try
        {
            await _chatService.StartAsync(_currentNickname);

            loginPanel.Visibility = Visibility.Collapsed;
            chatPanel.Visibility = Visibility.Visible;
            txtMessageInput.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не вдалося приєднатися до чату: {ex.Message}", "Помилка мережі", MessageBoxButton.OK, MessageBoxImage.Error);
        }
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

        try
        {
            await _chatService.SendUserMessageAsync(text);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка відправки: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnLeaveChat_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("Ви дійсно бажаєте вийти з чату?", "Підтвердження виходу", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        await _chatService.StopAsync();

        chatPanel.Visibility = Visibility.Collapsed;
        loginPanel.Visibility = Visibility.Visible;
        txtMessageWarning.Visibility = Visibility.Collapsed;
        txtMessageInput.Clear();
        _messages.Clear();
        txtNickname.Focus();
    }

    private void OnMessageReceived(ChatMessage message)
    {
        Dispatcher.Invoke(() =>
        {
            _messages.Add(message);
            messagesScrollViewer.ScrollToEnd();
        });
    }

    private void TxtNickname_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            BtnJoinChat_Click(sender, e);
        }
    }

    private void TxtNickname_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(txtNickname.Text))
        {
            txtNicknameError.Visibility = Visibility.Collapsed;
            txtNickname.BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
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
        await _chatService.StopAsync();
    }
}
