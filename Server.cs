using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    private const int DEFAULT_BUFLEN = 512;
    private const int DEFAULT_PORT = 27015;

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "ARTEM MALTSEV SERVER SIDE";
        Console.WriteLine("Процес сервера запущено!");

        try
        {
            var ipAddress = IPAddress.Any;
            var localEndPoint = new IPEndPoint(ipAddress, DEFAULT_PORT);

            var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            await Task.Run(() => listener.Bind(localEndPoint));
            await Task.Run(() => listener.Listen(10));

            Console.WriteLine("Починається прослуховування інформації від клієнта.\nБудь ласка, запустіть клієнтську програму!");

            var clientSocket = await listener.AcceptAsync();
            Console.WriteLine("Підключення з клієнтською програмою встановлено успішно!");

            listener.Close();
            await ProcessClientAsync(clientSocket);

            clientSocket.Close();
            Console.WriteLine("Процес сервера завершує свою роботу!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }

    private static async Task ProcessClientAsync(Socket clientSocket)
    {
        try
        {
            var buffer = new byte[DEFAULT_BUFLEN];

            while (true)
            {
                int bytesReceived = await clientSocket.ReceiveAsync(new ArraySegment<byte>(buffer), SocketFlags.None);
                if (bytesReceived > 0)
                {
                    await ProcessMessageImmediatelyAsync(clientSocket, buffer, bytesReceived);
                }
                else
                {
                    break;
                }
            }
        }
        catch (SocketException ex)
        {
            Console.WriteLine($"Помилка з'єднання: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка обробки клієнта: {ex.Message}");
        }
    }

    private static async Task ProcessMessageImmediatelyAsync(Socket clientSocket, byte[] buffer, int bytesReceived)
    {
        try
        {
            var message = Encoding.UTF8.GetString(buffer, 0, bytesReceived).TrimEnd('\0');
            Console.WriteLine($"Процес клієнта ARTEM MALTSEV надіслав повідомлення: {message}");
            string response = ProcessCommand(message);
            var responseBytes = Encoding.UTF8.GetBytes(response);
            await clientSocket.SendAsync(new ArraySegment<byte>(responseBytes), SocketFlags.None);
            Console.WriteLine($"Процес сервера надсилає відповідь: {response}");
        }
        catch (SocketException ex)
        {
            Console.WriteLine($"Помилка відправки відповіді: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка обробки повідомлення: {ex.Message}");

            try
            {
                var errorResponse = Encoding.UTF8.GetBytes($"Помилка сервера: {ex.Message}");
                await clientSocket.SendAsync(new ArraySegment<byte>(errorResponse), SocketFlags.None);
            }
            catch {}
        }
    }

    private static string ProcessCommand(string message)
    {
        string result;
        var lower_message = message.ToLower();
        if (lower_message == "time") result = GetTime();
        else if (lower_message == "date") result = GetDate();
        else if (lower_message == "weather") result = GetWeatherInfo();
        else if (lower_message == "euro") result = GetEuroRate();
        else if (lower_message == "btc") result = GetBitcoinRate();
        else
        {
            return "Невідома команда";
        }
        return result;
    }

    private static string GetTime()
    {
        return DateTime.Now.ToString("HH:mm:ss.fff");
    }

    private static string GetDate()
    {
        return DateTime.Now.ToString("dd-MM-yyyy");
    }

    private static string GetWeatherInfo()
    {
        var conditions = new[] { "сонячно", "хмарно", "дощ", "сніг" };
        var random = new Random();
        var city = "Одеса";
        var temp = random.Next(-10, 35);
        var condition = conditions[random.Next(conditions.Length)];

        return $"Погода в {city}: {temp}°C, {condition}";
    }

    private static string GetEuroRate()
    {
        var random = new Random();
        var rate = 40.0 + random.NextDouble() * 2;
        return $"Курс євро: {rate:F2} UAH";
    }

    private static string GetBitcoinRate()
    {
        var random = new Random();
        var rate = 11663152.0 + random.NextDouble() * 100;
        return $"Ціна біткоїну: ${rate:F2}";
    }
}