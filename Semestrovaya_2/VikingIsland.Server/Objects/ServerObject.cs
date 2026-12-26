using System.Net;
using System.Net.Sockets;
using VikingIsland.Server.Dispatchers;
using VikingIsland.Server.Hubs;
using VikingIsland.Server.Managers;

namespace VikingIsland.Server.Objects;

internal class ServerObject
{
    private readonly TcpListener _tcpListener = new 
        (IPAddress.Any, 8888);
    
    private readonly ConnectionHub _hub;
    private readonly MessageDispatcher _dispatcher;
    
    public ServerObject(
        ConnectionHub hub,
        MessageDispatcher dispatcher)
    {
        _hub = hub;
        _dispatcher = dispatcher;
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

                _hub.Add(client);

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

    internal Task HandleMessageAsync(
        ClientObject client,
        string jsonRequest)
    {
        return _dispatcher.HandleMessageAsync(client, jsonRequest);
    }

    protected internal void RemoveConnection(string id)
    {
        _hub.RemoveConnection(id);
    }

    private void Disconnect()
    {
        _hub.CloseAll();
        _tcpListener.Stop();
    }
}