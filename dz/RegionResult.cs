namespace dz;

public class RegionResult
{
    public string Code { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Center { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public string Timestamp { get; set; } = DateTime.Now.ToString("HH:mm:ss");

    public string DisplayTitle => $"{Region} ({Center})";
}
