namespace dz;

public class FibonacciCounter
{
    private readonly object _lock = new();

    public long n1;
    public long n2;
    public int evenCount;
    private int _iteration;

    public FibonacciCounter()
    {
        Reset();
    }

    public void Reset()
    {
        Monitor.Enter(_lock);
        try
        {
            n1 = 0;
            n2 = 1;
            evenCount = 0;
            _iteration = 0;
        }
        finally
        {
            Monitor.Exit(_lock);
        }
    }

    public (int iteration, long currentN1, long currentN2, int currentEvenCount) Step()
    {
        Monitor.Enter(_lock);
        try
        {
            int iter = Interlocked.Increment(ref _iteration);

            if (iter == 1)
            {
                n1 = 1;
                n2 = 1;
            }
            else
            {
                long next = n1 + n2;
                n1 = n2;
                n2 = next;

                if (n2 % 2 == 0)
                {
                    Interlocked.Increment(ref evenCount);
                }
            }

            return (iter, n1, n2, evenCount);
        }
        finally
        {
            Monitor.Exit(_lock);
        }
    }
}
