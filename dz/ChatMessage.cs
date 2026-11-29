using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;

namespace dz;

public enum MessageType
{
    UserMessage,
    UserJoined,
    UserLeft
}

public class ChatMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public MessageType Type { get; set; } = MessageType.UserMessage;

    [JsonIgnore]
    public bool IsOwnMessage { get; set; }

    [JsonIgnore]
    public bool IsSystemMessage => Type == MessageType.UserJoined || Type == MessageType.UserLeft;

    [JsonIgnore]
    public string FormattedTime => Timestamp.ToString("HH:mm");

    [JsonIgnore]
    public string SenderHeader => $"{Sender} • {FormattedTime}";

    [JsonIgnore]
    public Visibility UserMessageVisibility => IsSystemMessage ? Visibility.Collapsed : Visibility.Visible;

    [JsonIgnore]
    public Visibility SystemMessageVisibility => IsSystemMessage ? Visibility.Visible : Visibility.Collapsed;

    [JsonIgnore]
    public HorizontalAlignment Alignment => IsOwnMessage ? HorizontalAlignment.Right : HorizontalAlignment.Left;

    [JsonIgnore]
    public Brush BubbleBackground => IsOwnMessage
        ? new SolidColorBrush(Color.FromRgb(37, 99, 235))
        : new SolidColorBrush(Color.FromRgb(241, 245, 249));

    [JsonIgnore]
    public Brush TextColor => IsOwnMessage
        ? Brushes.White
        : new SolidColorBrush(Color.FromRgb(15, 23, 42));

    [JsonIgnore]
    public Brush MetaColor => IsOwnMessage
        ? new SolidColorBrush(Color.FromRgb(191, 219, 254))
        : new SolidColorBrush(Color.FromRgb(100, 116, 139));

    [JsonIgnore]
    public CornerRadius BubbleCornerRadius => IsOwnMessage
        ? new CornerRadius(16, 16, 2, 16)
        : new CornerRadius(16, 16, 16, 2);
}
