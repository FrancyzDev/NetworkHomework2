using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    private const int DEFAULT_BUFLEN = 512;
    private const int DEFAULT_PORT = 27015;

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "ARTEM MALTSEV CLIENT SIDE";
        try
        {
            var ipAddress = IPAddress.Loopback;
            var remoteEndPoint = new IPEndPoint(ipAddress, DEFAULT_PORT);

            var clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            await clientSocket.ConnectAsync(remoteEndPoint);
            Console.WriteLine("Підключення до сервера ARTEM MALTSEV встановлено");

            var sendingTask = Task.Run(async () =>
            {
                while (true)
                {
                    Console.WriteLine("1. Узнати час");
                    Console.WriteLine("2. Узнати дату");
                    Console.WriteLine("3. Узнати погоду в Одесi");
                    Console.WriteLine("4. Узнати курс евро");
                    Console.WriteLine("5. Узнати курс BTC");
                    Console.WriteLine("exit. Вийти");
                    Console.Write("Введіть повідомлення для надсилання серверу: ");
                    var message = Console.ReadLine();
                    if (message == "1") message = "time";
                    else if (message == "2") message = "date";
                    else if (message == "3") message = "weather";
                    else if (message == "4") message = "euro";
                    else if (message == "5") message = "btc";
                    else if (message == "exit") break;
                    var messageBytes = Encoding.UTF8.GetBytes(message);
                    await clientSocket.SendAsync(messageBytes);
                    Console.WriteLine($"Повідомлення надіслано: {message}");
                }
                clientSocket.Shutdown(SocketShutdown.Send);
            });
            var receivingTask = Task.Run(async () =>
            {
                var buffer = new byte[DEFAULT_BUFLEN];
                while (true)
                {
                    int bytesReceived = await clientSocket.ReceiveAsync(buffer);
                    if (bytesReceived > 0)
                    {
                        var response = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
                        Console.Clear();
                        Console.WriteLine($"\nВідповідь від сервера: {response}");
                    }
                    else
                        break;
                }
            });
            await Task.WhenAll(sendingTask, receivingTask);
            clientSocket.Close();
            Console.WriteLine("З’єднання з сервером закрито");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }
}