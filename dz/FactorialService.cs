using System.Diagnostics;
using System.Numerics;

namespace dz;

public class FactorialService
{
    public async Task<FactorialResult> CalculateFactorialAsync(int number, int delayMilliseconds)
    {
        var stopwatch = Stopwatch.StartNew();

        if (delayMilliseconds > 0)
        {
            await Task.Delay(delayMilliseconds);
        }

        BigInteger value = await Task.Run(() =>
        {
            if (number < 0)
            {
                throw new ArgumentException("Число не може бути меншим за нуль.");
            }

            if (number == 0 || number == 1)
            {
                return BigInteger.One;
            }

            BigInteger result = BigInteger.One;
            for (int i = 2; i <= number; i++)
            {
                result *= i;
            }

            return result;
        });

        stopwatch.Stop();

        return new FactorialResult
        {
            Number = number,
            Value = value,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
            Timestamp = DateTime.Now
        };
    }
}
