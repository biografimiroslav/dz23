namespace dz;

public class SearchResultItem
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public int OccurrencesCount { get; set; }
    public long FileSizeBytes { get; set; }

    public string FormattedSize
    {
        get
        {
            if (FileSizeBytes < 1024) return $"{FileSizeBytes} Б";
            if (FileSizeBytes < 1024 * 1024) return $"{FileSizeBytes / 1024.0:F1} КБ";
            return $"{FileSizeBytes / (1024.0 * 1024.0):F1} МБ";
        }
    }

    public string ToReportBlock()
    {
        return $"Назва файлу: {FileName}\nШлях до файлу: {FilePath}\nКількість входження слова: {OccurrencesCount}";
    }

    public override string ToString() => ToReportBlock();
}
