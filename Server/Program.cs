using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Server;

internal class Program
{
    private const int Port = 8888;
    private static readonly DatabaseService DbService = new();

    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "TCP Сервер - Визначення області за кодом автомобільного номера";

        Console.WriteLine("==========================================================");
        Console.WriteLine("  TCP Сервер визначення регіону автономера (База даних SQLite)");
        Console.WriteLine("==========================================================");

        Console.WriteLine("[СЕРВЕР] Ініціалізація бази даних...");
        await DbService.InitializeAsync();
        Console.WriteLine("[СЕРВЕР] База даних готова.");

        var listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();
        Console.WriteLine($"[СЕРВЕР] Сервер запущено на порті {Port}. Очікування підключень...");
        Console.WriteLine("----------------------------------------------------------");

        while (true)
        {
            try
            {
                var client = await listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(client));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ПОМИЛКА] {ex.Message}");
            }
        }
    }

    private static async Task HandleClientAsync(TcpClient client)
    {
        string clientEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
        Console.WriteLine($"[+КЛІЄНТ] Підключено: {clientEndpoint}");

        try
        {
            using (client)
            await using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            await using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                string? requestLine;
                while ((requestLine = await reader.ReadLineAsync()) != null)
                {
                    Console.WriteLine($"[ЗАПИТ від {clientEndpoint}]: {requestLine}");
                    string response = await ProcessRequestAsync(requestLine);
                    Console.WriteLine($"[ВІДПОВІДЬ для {clientEndpoint}]: {response}");
                    await writer.WriteLineAsync(response);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[-КЛІЄНТ] Помилка або клієнт відключився ({clientEndpoint}): {ex.Message}");
        }
        finally
        {
            Console.WriteLine($"[-КЛІЄНТ] Сесію завершено: {clientEndpoint}");
        }
    }

    private static async Task<string> ProcessRequestAsync(string request)
    {
        if (string.IsNullOrWhiteSpace(request))
        {
            return "ERROR:Порожній запит";
        }

        string trimmed = request.Trim();

        if (trimmed.StartsWith("CODE:", StringComparison.OrdinalIgnoreCase))
        {
            string code = trimmed.Substring(5).Trim();
            var result = await DbService.FindByCodeAsync(code);

            if (result.HasValue)
            {
                return $"FOUND:{result.Value.Code}|{result.Value.Region}|{result.Value.Center}";
            }

            return "NOT_FOUND:Область за таким кодом не знайдена";
        }

        if (trimmed.StartsWith("REGION:", StringComparison.OrdinalIgnoreCase))
        {
            string regionQuery = trimmed.Substring(7).Trim();
            var list = await DbService.FindByRegionAsync(regionQuery);

            if (list.Count > 0)
            {
                var entries = list.Select(x => $"{x.Code}|{x.Region}|{x.Center}");
                return "LIST:" + string.Join(";", entries);
            }

            return "NOT_FOUND:Кодів для цієї області не знайдено";
        }

        if (trimmed.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var list = await DbService.GetAllAsync();
            var entries = list.Select(x => $"{x.Code}|{x.Region}|{x.Center}");
            return "LIST:" + string.Join(";", entries);
        }

        return "ERROR:Невідомий формат команди. Використовуйте CODE:<код>, REGION:<назва> або ALL";
    }
}
