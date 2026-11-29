using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace dz;

public class RawMessageDto
{
    public string Sender { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public int ActiveCount { get; set; }
    public int MaxCount { get; set; }
}

public class TcpChatClient
{
    private TcpClient? _tcpClient;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _cancellationTokenSource;
    private string _currentUserName = string.Empty;

    public event Action<ChatMessageItem>? MessageReceived;
    public event Action? Disconnected;

    public async Task<(bool Success, string Message, int MaxParticipants)> ConnectAsync(string ip, int port, string userName)
    {
        _currentUserName = userName;

        try
        {
            _tcpClient = new TcpClient();
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await _tcpClient.ConnectAsync(ip, port, timeoutCts.Token);

            var stream = _tcpClient.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            await _writer.WriteLineAsync($"LOGIN:{_currentUserName}");

            string? response = await _reader.ReadLineAsync(timeoutCts.Token);
            if (response == null)
            {
                return (false, "Сервер закрив з'єднання", 0);
            }

            if (response.StartsWith("OK:", StringComparison.OrdinalIgnoreCase))
            {
                int max = 5;
                string payload = response.Substring(3);
                var parts = payload.Split('|');
                if (parts.Length > 1 && int.TryParse(parts[1], out int parsedMax))
                {
                    max = parsedMax;
                }

                _cancellationTokenSource = new CancellationTokenSource();
                _ = Task.Run(() => ReceiveLoopAsync(_cancellationTokenSource.Token));

                return (true, parts[0], max);
            }

            if (response.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
            {
                string errorMsg = response.Substring(6);
                await DisconnectAsync();
                return (false, errorMsg, 0);
            }

            return (false, response, 0);
        }
        catch (Exception ex)
        {
            await DisconnectAsync();
            return (false, $"Не вдалося під'єднатися до сервера: {ex.Message}", 0);
        }
    }

    public async Task SendMessageAsync(string text)
    {
        if (_writer != null)
        {
            await _writer.WriteLineAsync($"MSG:{text}");
        }
    }

    public async Task DisconnectAsync()
    {
        try
        {
            if (_writer != null)
            {
                await _writer.WriteLineAsync("LEAVE");
            }
        }
        catch
        {
        }

        _cancellationTokenSource?.Cancel();

        _writer?.Dispose();
        _reader?.Dispose();
        _tcpClient?.Close();
        _tcpClient?.Dispose();

        _writer = null;
        _reader = null;
        _tcpClient = null;
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _reader != null)
        {
            try
            {
                string? line = await _reader.ReadLineAsync(cancellationToken);
                if (line == null)
                {
                    break;
                }

                var dto = JsonSerializer.Deserialize<RawMessageDto>(line);
                if (dto != null)
                {
                    var item = new ChatMessageItem
                    {
                        Sender = dto.Sender,
                        Time = dto.Time,
                        Text = dto.Text,
                        IsSystem = dto.IsSystem,
                        IsOwn = !dto.IsSystem && string.Equals(dto.Sender, _currentUserName, StringComparison.Ordinal),
                        ActiveCount = dto.ActiveCount,
                        MaxCount = dto.MaxCount
                    };

                    MessageReceived?.Invoke(item);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                break;
            }
        }

        Disconnected?.Invoke();
    }
}
