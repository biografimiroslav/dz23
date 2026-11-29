using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Server;

public class ChatMessagePayload
{
    public string Sender { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public int ActiveCount { get; set; }
    public int MaxCount { get; set; }
}

internal class Program
{
    private const int Port = 9000;
    private const int MaxParticipants = 5;

    private static readonly List<ClientHandler> Clients = new();
    private static readonly object LockObj = new();

    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = $"TCP Чат Сервер (Ліміт учасників: {MaxParticipants})";

        Console.WriteLine("==========================================================");
        Console.WriteLine("        TCP Сервер групового обміну повідомленнями        ");
        Console.WriteLine("==========================================================");
        Console.WriteLine($"[НАЛАШТУВАННЯ] Порт: {Port}");
        Console.WriteLine($"[НАЛАШТУВАННЯ] Максимальна кількість учасників: {MaxParticipants}");
        Console.WriteLine("----------------------------------------------------------");

        var listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();
        Console.WriteLine($"[СЕРВЕР] Очікування підключень клієнтів на порті {Port}...");

        while (true)
        {
            try
            {
                var tcpClient = await listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(tcpClient));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ПОМИЛКА] {ex.Message}");
            }
        }
    }

    private static async Task HandleClientAsync(TcpClient tcpClient)
    {
        var stream = tcpClient.GetStream();
        var reader = new StreamReader(stream, Encoding.UTF8);
        var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        string clientEndpoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown";
        string? clientName = null;
        ClientHandler? clientHandler = null;

        try
        {
            string? firstLine = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(firstLine) || !firstLine.StartsWith("LOGIN:", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("ERROR:Необхідно передати ім'я у форматі LOGIN:<ім'я>");
                tcpClient.Close();
                return;
            }

            clientName = firstLine.Substring(6).Trim();

            if (string.IsNullOrWhiteSpace(clientName))
            {
                await writer.WriteLineAsync("ERROR:Ім'я не може бути порожнім");
                tcpClient.Close();
                return;
            }

            lock (LockObj)
            {
                if (Clients.Count >= MaxParticipants)
                {
                    Console.WriteLine($"[ВІДХИЛЕНО] {clientName} ({clientEndpoint}) - досягнуто ліміт ({MaxParticipants} учасників)");
                    writer.WriteLine($"ERROR:Досягнуто максимальну кількість учасників у бесіді ({MaxParticipants}). Підключення відхилено.");
                    tcpClient.Close();
                    return;
                }

                if (Clients.Any(c => string.Equals(c.Name, clientName, StringComparison.OrdinalIgnoreCase)))
                {
                    writer.WriteLine($"ERROR:Учасник з ім'ям \"{clientName}\" вже присутній у бесіді");
                    tcpClient.Close();
                    return;
                }

                clientHandler = new ClientHandler(clientName, tcpClient, reader, writer);
                Clients.Add(clientHandler);
            }

            await writer.WriteLineAsync($"OK:Успішне підключення|{MaxParticipants}");
            Console.WriteLine($"[+ВХІД] {clientName} під'єднався ({clientEndpoint}). Учасників: {Clients.Count}/{MaxParticipants}");

            await BroadcastSystemMessageAsync($"{clientName} приєднався(-лася) до бесіди");

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (line.Equals("LEAVE", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (line.StartsWith("MSG:", StringComparison.OrdinalIgnoreCase))
                {
                    string messageText = line.Substring(4).Trim();
                    if (!string.IsNullOrEmpty(messageText))
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {clientName}: {messageText}");
                        await BroadcastUserMessageAsync(clientName, messageText);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ПОМИЛКА КЛІЄНТА] {clientName ?? clientEndpoint}: {ex.Message}");
        }
        finally
        {
            if (clientHandler != null)
            {
                lock (LockObj)
                {
                    Clients.Remove(clientHandler);
                }

                Console.WriteLine($"[-ВИХІД] {clientHandler.Name} покинув бесіду. Учасників: {Clients.Count}/{MaxParticipants}");
                await BroadcastSystemMessageAsync($"{clientHandler.Name} покинув(-ла) бесіду");
            }

            tcpClient.Close();
        }
    }

    private static async Task BroadcastUserMessageAsync(string sender, string text)
    {
        var payload = new ChatMessagePayload
        {
            Sender = sender,
            Time = DateTime.Now.ToString("HH:mm:ss"),
            Text = text,
            IsSystem = false,
            ActiveCount = Clients.Count,
            MaxCount = MaxParticipants
        };

        await BroadcastAsync(payload);
    }

    private static async Task BroadcastSystemMessageAsync(string text)
    {
        var payload = new ChatMessagePayload
        {
            Sender = "СЕРВЕР",
            Time = DateTime.Now.ToString("HH:mm:ss"),
            Text = text,
            IsSystem = true,
            ActiveCount = Clients.Count,
            MaxCount = MaxParticipants
        };

        await BroadcastAsync(payload);
    }

    private static async Task BroadcastAsync(ChatMessagePayload payload)
    {
        string json = JsonSerializer.Serialize(payload);
        List<ClientHandler> activeClients;

        lock (LockObj)
        {
            activeClients = Clients.ToList();
        }

        foreach (var client in activeClients)
        {
            try
            {
                await client.Writer.WriteLineAsync(json);
            }
            catch
            {
            }
        }
    }

    private record ClientHandler(string Name, TcpClient Client, StreamReader Reader, StreamWriter Writer);
}
