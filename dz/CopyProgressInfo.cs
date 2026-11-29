namespace dz;

public class CopyProgressInfo
{
    public int TotalFiles { get; set; }
    public int CopiedFiles { get; set; }
    public long TotalBytes { get; set; }
    public long CopiedBytes { get; set; }
    public string CurrentFileName { get; set; } = string.Empty;

    public double Percentage
    {
        get
        {
            if (TotalBytes > 0)
            {
                return Math.Clamp((double)CopiedBytes / TotalBytes * 100.0, 0.0, 100.0);
            }

            if (TotalFiles > 0)
            {
                return Math.Clamp((double)CopiedFiles / TotalFiles * 100.0, 0.0, 100.0);
            }

            return 0.0;
        }
    }
}
