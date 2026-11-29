using System.Windows;
using System.Windows.Media;

namespace dz;

public class ChatMessageItem
{
    public string Sender { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public bool IsOwn { get; set; }
    public int ActiveCount { get; set; }
    public int MaxCount { get; set; }

    public string HeaderText => $"{Sender} • {Time}";

    public Visibility SystemVisibility => IsSystem ? Visibility.Visible : Visibility.Collapsed;
    public Visibility UserVisibility => IsSystem ? Visibility.Collapsed : Visibility.Visible;

    public HorizontalAlignment Alignment => IsOwn ? HorizontalAlignment.Right : HorizontalAlignment.Left;

    public Brush BubbleBackground => IsOwn
        ? new SolidColorBrush(Color.FromRgb(37, 99, 235))
        : new SolidColorBrush(Color.FromRgb(241, 245, 249));

    public Brush TextColor => IsOwn
        ? Brushes.White
        : new SolidColorBrush(Color.FromRgb(15, 23, 42));

    public Brush HeaderColor => IsOwn
        ? new SolidColorBrush(Color.FromRgb(191, 219, 254))
        : new SolidColorBrush(Color.FromRgb(100, 116, 139));

    public CornerRadius BubbleCornerRadius => IsOwn
        ? new CornerRadius(16, 16, 2, 16)
        : new CornerRadius(16, 16, 16, 2);
}
