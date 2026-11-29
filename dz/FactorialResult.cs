using System.Numerics;

namespace dz;

public class FactorialResult
{
    public int Number { get; set; }
    public BigInteger Value { get; set; }
    public long ElapsedMilliseconds { get; set; }
    public DateTime Timestamp { get; set; }

    public string Title => $"{Number}! =";
    public string FormattedValue => Value.ToString();
    public string Summary => $"{Number}! = {Value}";
    public string Details => $"Час обчислення: {ElapsedMilliseconds} мс | {Timestamp:HH:mm:ss}";

    public override string ToString() => $"{Summary} ({Details})";
}
