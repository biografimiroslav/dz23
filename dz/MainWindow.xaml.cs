using System.ComponentModel;
using System.Numerics;
using System.Windows;

namespace dz;

public partial class MainWindow : Window
{
    private Thread? _primeThread;
    private volatile bool _isPrimeRunning;
    private readonly ManualResetEventSlim _primePauseEvent = new(true);
    private int _primeCount;

    private Thread? _fibThread;
    private volatile bool _isFibRunning;
    private readonly ManualResetEventSlim _fibPauseEvent = new(true);
    private int _fibCount;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnWindowClosing;
    }

    private void OnStartPrimeClick(object sender, RoutedEventArgs e)
    {
        if (_isPrimeRunning)
        {
            return;
        }

        long from = 2;
        if (!string.IsNullOrWhiteSpace(TxtPrimeFrom.Text) && long.TryParse(TxtPrimeFrom.Text.Trim(), out long parsedFrom))
        {
            from = Math.Max(2, parsedFrom);
        }

        long? to = null;
        if (!string.IsNullOrWhiteSpace(TxtPrimeTo.Text) && long.TryParse(TxtPrimeTo.Text.Trim(), out long parsedTo))
        {
            to = parsedTo;
        }

        int delay = 100;
        if (int.TryParse(TxtPrimeDelay.Text.Trim(), out int parsedDelay))
        {
            delay = Math.Max(0, parsedDelay);
        }

        _isPrimeRunning = true;
        _primePauseEvent.Set();
        BtnStartPrime.IsEnabled = false;
        BtnPausePrime.IsEnabled = true;
        BtnStopPrime.IsEnabled = true;
        BtnPausePrime.Content = "Пауза";
        TxtPrimeStatus.Text = $"Статус: Працює | Згенеровано: {_primeCount}";

        _primeThread = new Thread(() => RunPrimeGenerator(from, to, delay))
        {
            IsBackground = true
        };
        _primeThread.Start();
    }

    private void RunPrimeGenerator(long from, long? to, int delay)
    {
        long current = from;

        while (_isPrimeRunning)
        {
            _primePauseEvent.Wait();

            if (!_isPrimeRunning)
            {
                break;
            }

            if (to.HasValue && current > to.Value)
            {
                break;
            }

            if (IsPrime(current))
            {
                long primeFound = current;
                Dispatcher.Invoke(() =>
                {
                    _primeCount++;
                    ListPrimes.Items.Add($"[{_primeCount}] {primeFound}");
                    ListPrimes.ScrollIntoView(ListPrimes.Items[^1]);
                    TxtPrimeStatus.Text = $"Статус: Працює | Згенеровано: {_primeCount}";
                });
            }

            current++;

            if (delay > 0)
            {
                Thread.Sleep(delay);
            }
        }

        Dispatcher.Invoke(() =>
        {
            _isPrimeRunning = false;
            BtnStartPrime.IsEnabled = true;
            BtnPausePrime.IsEnabled = false;
            BtnStopPrime.IsEnabled = false;
            BtnPausePrime.Content = "Пауза";
            TxtPrimeStatus.Text = $"Статус: Завершено | Згенеровано: {_primeCount}";
        });
    }

    private static bool IsPrime(long n)
    {
        if (n <= 1) return false;
        if (n <= 3) return true;
        if (n % 2 == 0 || n % 3 == 0) return false;

        for (long i = 5; i * i <= n; i += 6)
        {
            if (n % i == 0 || n % (i + 2) == 0)
            {
                return false;
            }
        }

        return true;
    }

    private void OnPausePrimeClick(object sender, RoutedEventArgs e)
    {
        if (!_isPrimeRunning) return;

        if (_primePauseEvent.IsSet)
        {
            _primePauseEvent.Reset();
            BtnPausePrime.Content = "Продовжити";
            TxtPrimeStatus.Text = $"Статус: Призупинено | Згенеровано: {_primeCount}";
        }
        else
        {
            _primePauseEvent.Set();
            BtnPausePrime.Content = "Пауза";
            TxtPrimeStatus.Text = $"Статус: Працює | Згенеровано: {_primeCount}";
        }
    }

    private void OnStopPrimeClick(object sender, RoutedEventArgs e)
    {
        _isPrimeRunning = false;
        _primePauseEvent.Set();
    }

    private void OnClearPrimeClick(object sender, RoutedEventArgs e)
    {
        ListPrimes.Items.Clear();
        _primeCount = 0;
        TxtPrimeStatus.Text = $"Статус: {(_isPrimeRunning ? "Працює" : "Зупинено")} | Згенеровано: 0";
    }

    private void OnStartFibClick(object sender, RoutedEventArgs e)
    {
        if (_isFibRunning)
        {
            return;
        }

        BigInteger? limit = null;
        if (!string.IsNullOrWhiteSpace(TxtFibLimit.Text) && BigInteger.TryParse(TxtFibLimit.Text.Trim(), out BigInteger parsedLimit))
        {
            limit = parsedLimit;
        }

        int delay = 100;
        if (int.TryParse(TxtFibDelay.Text.Trim(), out int parsedDelay))
        {
            delay = Math.Max(0, parsedDelay);
        }

        _isFibRunning = true;
        _fibPauseEvent.Set();
        BtnStartFib.IsEnabled = false;
        BtnPauseFib.IsEnabled = true;
        BtnStopFib.IsEnabled = true;
        BtnPauseFib.Content = "Пауза";
        TxtFibStatus.Text = $"Статус: Працює | Згенеровано: {_fibCount}";

        _fibThread = new Thread(() => RunFibonacciGenerator(limit, delay))
        {
            IsBackground = true
        };
        _fibThread.Start();
    }

    private void RunFibonacciGenerator(BigInteger? limit, int delay)
    {
        BigInteger a = 0;
        BigInteger b = 1;

        while (_isFibRunning)
        {
            _fibPauseEvent.Wait();

            if (!_isFibRunning)
            {
                break;
            }

            if (limit.HasValue && a > limit.Value)
            {
                break;
            }

            BigInteger current = a;
            Dispatcher.Invoke(() =>
            {
                _fibCount++;
                ListFibonacci.Items.Add($"[{_fibCount}] {current}");
                ListFibonacci.ScrollIntoView(ListFibonacci.Items[^1]);
                TxtFibStatus.Text = $"Статус: Працює | Згенеровано: {_fibCount}";
            });

            BigInteger next = a + b;
            a = b;
            b = next;

            if (delay > 0)
            {
                Thread.Sleep(delay);
            }
        }

        Dispatcher.Invoke(() =>
        {
            _isFibRunning = false;
            BtnStartFib.IsEnabled = true;
            BtnPauseFib.IsEnabled = false;
            BtnStopFib.IsEnabled = false;
            BtnPauseFib.Content = "Пауза";
            TxtFibStatus.Text = $"Статус: Завершено | Згенеровано: {_fibCount}";
        });
    }

    private void OnPauseFibClick(object sender, RoutedEventArgs e)
    {
        if (!_isFibRunning) return;

        if (_fibPauseEvent.IsSet)
        {
            _fibPauseEvent.Reset();
            BtnPauseFib.Content = "Продовжити";
            TxtFibStatus.Text = $"Статус: Призупинено | Згенеровано: {_fibCount}";
        }
        else
        {
            _fibPauseEvent.Set();
            BtnPauseFib.Content = "Пауза";
            TxtFibStatus.Text = $"Статус: Працює | Згенеровано: {_fibCount}";
        }
    }

    private void OnStopFibClick(object sender, RoutedEventArgs e)
    {
        _isFibRunning = false;
        _fibPauseEvent.Set();
    }

    private void OnClearFibClick(object sender, RoutedEventArgs e)
    {
        ListFibonacci.Items.Clear();
        _fibCount = 0;
        TxtFibStatus.Text = $"Статус: {(_isFibRunning ? "Працює" : "Зупинено")} | Згенеровано: 0";
    }

    private void OnStartAllClick(object sender, RoutedEventArgs e)
    {
        OnStartPrimeClick(sender, e);
        OnStartFibClick(sender, e);
    }

    private void OnStopAllClick(object sender, RoutedEventArgs e)
    {
        OnStopPrimeClick(sender, e);
        OnStopFibClick(sender, e);
    }

    private void OnClearAllClick(object sender, RoutedEventArgs e)
    {
        OnClearPrimeClick(sender, e);
        OnClearFibClick(sender, e);
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        _isPrimeRunning = false;
        _primePauseEvent.Set();

        _isFibRunning = false;
        _fibPauseEvent.Set();
    }
}
