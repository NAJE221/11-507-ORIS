using System.Net.Sockets;

namespace DotAndGame.Client;

internal class ClientAsync(string host, int port)
{
    private StreamReader? _streamReader;
    private StreamWriter? _streamWriter;
    
    private readonly TcpClient _tcpClient = new ();
    
    private string? _userName;

    public async Task Connect()
    {
        await _tcpClient.ConnectAsync(host, port);
        
        var tspClientHasStream = GetStream();

        if (!tspClientHasStream)
            return;
        
        Console.Write("Введите свое имя: ");
        
        _userName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(_userName))
            _userName = "Аноним";
        
        Console.WriteLine($"Добро пожаловать, {_userName}");
        
        var task = Task.Run(ReceiveMessageAsync);
        
        await SendMessageAsync(_streamWriter!);
        
        _streamWriter?.Close();
        _streamReader?.Close();
        
        await task;
    }

    private async Task SendMessageAsync(StreamWriter writer)
    {
        await writer.WriteLineAsync(_userName);
        await writer.FlushAsync();
        Console.WriteLine("Для отправки сообщений введите сообщение и нажмите Enter");
 
        while (true)
        {
            var message = Console.ReadLine();
            
            if (message == null) 
                break;
            
            await writer.WriteLineAsync(message);
            await writer.FlushAsync();
        }
    }
    
    private bool GetStream()
    {
        try
        {
            var stream = _tcpClient.GetStream();
            _streamReader = new StreamReader(stream);
            _streamWriter = new StreamWriter(stream);
        }
        catch(Exception e)
        {
            Console.WriteLine($"Не удалось подключиться к {host}:{port}: {e.Message}");
            return false;
        }
        return true;
    }

    private async Task ReceiveMessageAsync()
    {
        while (true)
        {
            try
            {
                var message = await _streamReader.ReadLineAsync();
                if (string.IsNullOrEmpty(message)) 
                    continue; 
                Print(message);
            }
            catch
            {
                break;
            }
        }
    }

    private static void Print(string message)
    {
        if (OperatingSystem.IsWindows())    // если ОС Windows
        {
            var position = Console.GetCursorPosition(); // получаем текущую позицию курсора
            var left = position.Left;   // смещение в символах относительно левого края
            var top = position.Top;     // смещение в строках относительно верха
            // копируем ранее введенные символы в строке на следующую строку
            Console.MoveBufferArea(0, top, left, 1, 0, top + 1);
            // устанавливаем курсор в начало текущей строки
            Console.SetCursorPosition(0, top);
            // в текущей строке выводит полученное сообщение
            Console.WriteLine(message);
            // переносим курсор на следующую строку
            // и пользователь продолжает ввод уже на следующей строке
            Console.SetCursorPosition(left, top + 1);
        }
        else Console.WriteLine(message);
    }
}