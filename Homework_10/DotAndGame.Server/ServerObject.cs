using System.Net;
using System.Net.Sockets;

namespace DotAndGame.Server;

internal class ServerObject
{
    private readonly TcpListener _tcpListener = new (IPAddress.Any, 8888);

    private readonly List<ClientObject> _clientObjects = [];
    
    protected internal void RemoveConnection(string id)
    {
        var client = _clientObjects.FirstOrDefault(c => c.Id == id);

        if (client != null)
            _clientObjects.Remove(client);

        client?.Close();
    }

    protected internal async Task ListenAsync()
    {
        try
        {
            _tcpListener.Start();
            Console.WriteLine("Сервер запущен. Ожидание подключений...");

            while (true)
            {
                var tcpClientObject = await _tcpListener.AcceptTcpClientAsync();

                var client = new ClientObject(tcpClientObject, this);

                _clientObjects.Add(client);

                _ = client.ProcessAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Disconnect();
        }
    }

    protected internal async Task BroadcastMessageAsync(string message, string id)
    {
        foreach (var client in _clientObjects)
        {
            await client.Writer.WriteLineAsync(message);
            await client.Writer.FlushAsync();
        }
    }

    private void Disconnect()
    {
        foreach (var client in _clientObjects)
            client.Close();

        _tcpListener.Stop();
    }
}