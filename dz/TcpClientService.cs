using System.IO;
using System.Net.Sockets;
using System.Text;

namespace dz;

public class TcpClientService
{
    public async Task<string> SendCommandAsync(string ip, int port, string command)
    {
        using var client = new TcpClient();

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await client.ConnectAsync(ip, port, cts.Token);

        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        await using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        await writer.WriteLineAsync(command);
        string? response = await reader.ReadLineAsync(cts.Token);

        return response ?? "ERROR:Сервер не повернув відповіді";
    }

    public async Task<bool> CheckConnectionAsync(string ip, int port)
    {
        try
        {
            using var client = new TcpClient();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            await client.ConnectAsync(ip, port, cts.Token);
            return client.Connected;
        }
        catch
        {
            return false;
        }
    }
}
