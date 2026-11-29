using System.Diagnostics;

namespace dz;

public class ProcessItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StartTime { get; set; } = "-";
    public string TotalProcessorTime { get; set; } = "-";
    public string Status { get; set; } = "Працює";
    public string Priority { get; set; } = "-";
    public string MemoryMB { get; set; } = "-";
    public string UserName { get; set; } = "-";
    public int ThreadsCount { get; set; }
    public string FilePath { get; set; } = "-";

    public static ProcessItem FromProcess(Process p)
    {
        var item = new ProcessItem
        {
            Id = p.Id,
            Name = p.ProcessName
        };

        try
        {
            item.Status = p.Responding ? "Працює" : "Не відповідає";
        }
        catch
        {
            item.Status = "Невідомо";
        }

        try
        {
            item.MemoryMB = $"{p.WorkingSet64 / (1024 * 1024)} МБ";
        }
        catch
        {
            item.MemoryMB = "-";
        }

        try
        {
            item.ThreadsCount = p.Threads.Count;
        }
        catch
        {
            item.ThreadsCount = 0;
        }

        try
        {
            item.Priority = p.PriorityClass.ToString();
        }
        catch
        {
            item.Priority = "Доступ обмежено";
        }

        try
        {
            item.StartTime = p.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
        }
        catch
        {
            item.StartTime = "-";
        }

        try
        {
            item.TotalProcessorTime = p.TotalProcessorTime.ToString(@"hh\:mm\:ss");
        }
        catch
        {
            item.TotalProcessorTime = "-";
        }

        try
        {
            item.FilePath = p.MainModule?.FileName ?? "-";
        }
        catch
        {
            item.FilePath = "Доступ обмежено";
        }

        try
        {
            item.UserName = Environment.UserName;
        }
        catch
        {
            item.UserName = "-";
        }

        return item;
    }
}
