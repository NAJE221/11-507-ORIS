namespace DotAndGame.Services;
using System.Net.Sockets;

public class TcpChatClient : IDisposable
{
    private TcpClient? _tcpClient;

    private StreamReader? _streamReader;
    private StreamWriter? _streamWriter;
    
    public event Action<string>? MessageReceived;
    
    public async Task ConnectAsync(
        string host, 
        int port,
        string userName)
    {
        if (_tcpClient is not null)
            throw new InvalidOperationException("Клиент уже подключён.");
        
        var client = new TcpClient();

        try
        {
            await client.ConnectAsync(host, port);
            
            GetStream(client);
            
            _tcpClient = client;
            
            if (string.IsNullOrWhiteSpace(userName))
                        userName = "Аноним";
            
            await _streamWriter!.WriteLineAsync(userName);

            
            _ = ReceiveMessageAsync();
            
        }
        catch
        {
            client.Dispose();
            _streamWriter?.Dispose();
            _streamReader?.Dispose();
            
            _streamWriter =  null;
            _streamReader = null;
            _tcpClient = null;
            
            throw;
        }
        

    }

    public async Task SendMessageAsync(string message)
    {
        if (_streamWriter is null)
            throw new InvalidOperationException("Нет подключения к серверу.");

        await _streamWriter.WriteLineAsync(message);
    }
    
    private void GetStream(TcpClient tcpClient)
    {
        var stream = tcpClient.GetStream();
        _streamReader = new StreamReader(stream);
        _streamWriter = new StreamWriter(stream)
        {
            AutoFlush = true
        };
    }

    private async Task ReceiveMessageAsync()
    {
        try
        {
            while (_streamReader is not null)
            {
                var message = await _streamReader.ReadLineAsync();

                if (message is null)
                    break;

                MessageReceived?.Invoke(message);
            }
        }
        catch (IOException)
        {
        }
        catch (ObjectDisposedException)
        {
        }
    }
    

    public void Dispose()
    {
        _streamReader?.Dispose();
        _streamWriter?.Dispose();
        _tcpClient?.Dispose();
        
        _streamReader = null;
        _streamWriter = null;
        _tcpClient = null;
    }
}