using System.Windows;

namespace dz;

public partial class ProcessDetailWindow : Window
{
    public ProcessDetailWindow(ProcessItem item)
    {
        InitializeComponent();

        TxtHeader.Text = $"Процес: {item.Name} (PID: {item.Id})";
        TxtName.Text = $"Назва процесу: {item.Name}";
        TxtId.Text = $"Ідентифікатор (PID): {item.Id}";
        TxtStatus.Text = $"Поточний стан: {item.Status}";
        TxtPriority.Text = $"Рівень пріоритету: {item.Priority}";
        TxtStartTime.Text = $"Час запуску: {item.StartTime}";
        TxtCpuTime.Text = $"Процесорний час: {item.TotalProcessorTime}";
        TxtMemory.Text = $"Використання пам'яті: {item.MemoryMB}";
        TxtThreads.Text = $"Кількість потоків: {item.ThreadsCount}";
        TxtFilePath.Text = $"Шлях до файлу: {item.FilePath}";
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
