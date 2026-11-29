using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace dz;

public class ChatNetworkService
{
    private const string MulticastIp = "239.0.0.222";
    private const int Port = 11500;

    private Socket? _socket;
    private CancellationTokenSource? _cancellationTokenSource;
    private string _currentNickname = string.Empty;

    public event Action<ChatMessage>? MessageReceived;

    public async Task StartAsync(string nickname)
    {
        _currentNickname = nickname;
        _cancellationTokenSource = new CancellationTokenSource();

        var multicastAddress = IPAddress.Parse(MulticastIp);

        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        _socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        _socket.Bind(new IPEndPoint(IPAddress.Any, Port));
        _socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, new MulticastOption(multicastAddress, IPAddress.Any));
        _socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, 2);

        _ = Task.Run(() => ReceiveLoopAsync(_cancellationTokenSource.Token));

        var joinMessage = new ChatMessage
        {
            Sender = _currentNickname,
            Text = $"{_currentNickname} приєднався(-лася) до чату",
            Type = MessageType.UserJoined
        };

        await BroadcastMessageAsync(joinMessage);
    }

    public async Task SendUserMessageAsync(string text)
    {
        var message = new ChatMessage
        {
            Sender = _currentNickname,
            Text = text,
            Type = MessageType.UserMessage
        };

        await BroadcastMessageAsync(message);
    }

    public async Task StopAsync()
    {
        if (_socket == null)
        {
            return;
        }

        try
        {
            var leaveMessage = new ChatMessage
            {
                Sender = _currentNickname,
                Text = $"{_currentNickname} покинув(-ла) чат",
                Type = MessageType.UserLeft
            };

            await BroadcastMessageAsync(leaveMessage);
        }
        catch
        {
        }

        _cancellationTokenSource?.Cancel();

        try
        {
            var multicastAddress = IPAddress.Parse(MulticastIp);
            _socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.DropMembership, new MulticastOption(multicastAddress, IPAddress.Any));
        }
        catch
        {
        }

        _socket.Close();
        _socket.Dispose();
        _socket = null;

        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;
    }

    private async Task BroadcastMessageAsync(ChatMessage message)
    {
        if (_socket == null)
        {
            return;
        }

        string json = JsonSerializer.Serialize(message);
        byte[] data = Encoding.UTF8.GetBytes(json);
        var targetEndPoint = new IPEndPoint(IPAddress.Parse(MulticastIp), Port);

        await _socket.SendToAsync(data, SocketFlags.None, targetEndPoint);
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[65535];

        while (!cancellationToken.IsCancellationRequested && _socket != null)
        {
            try
            {
                var result = await _socket.ReceiveFromAsync(buffer, SocketFlags.None, new IPEndPoint(IPAddress.Any, 0));

                if (result.ReceivedBytes > 0)
                {
                    string json = Encoding.UTF8.GetString(buffer, 0, result.ReceivedBytes);
                    var message = JsonSerializer.Deserialize<ChatMessage>(json);

                    if (message != null)
                    {
                        message.IsOwnMessage = string.Equals(message.Sender, _currentNickname, StringComparison.Ordinal);
                        MessageReceived?.Invoke(message);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch
            {
            }
        }
    }
}
