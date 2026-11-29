namespace dz;

public class SearchProgressInfo
{
    public int TotalFiles { get; set; }
    public int ProcessedFiles { get; set; }
    public int MatchesCount { get; set; }
    public string CurrentFileName { get; set; } = string.Empty;

    public double Percentage => TotalFiles > 0 ? Math.Clamp((double)ProcessedFiles / TotalFiles * 100.0, 0.0, 100.0) : 0.0;
}
