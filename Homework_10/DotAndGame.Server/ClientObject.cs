using System.Net.Sockets;

namespace DotAndGame.Server;

internal class ClientObject
{
    protected internal string Id { get;} = Guid.NewGuid().ToString();
    protected internal StreamWriter Writer { get;}
    private StreamReader Reader { get;}

    private readonly ServerObject _server; 
    private readonly TcpClient  _client;
    
    public ClientObject(TcpClient tcpClientObject, 
        ServerObject serverObject)
    {
        _server = serverObject;
        _client = tcpClientObject;
        var stream = tcpClientObject.GetStream();
        Reader = new StreamReader(stream);
        Writer = new StreamWriter(stream);
    }
 
    public async Task ProcessAsync()
    {
        try
        {
            var userName = await Reader.ReadLineAsync();
            var message = $"{userName} вошел в чат";
            await _server.BroadcastMessageAsync(message, Id);
            Console.WriteLine(message);
            
            while (true)
            {
                try
                {
                    message = await Reader.ReadLineAsync();
                    
                    if (message == null) 
                        continue;
                    
                    message = $"{userName}: {message}";
                    Console.WriteLine(message);
                    await _server.BroadcastMessageAsync(message, Id);
                }
                catch
                {
                    message = $"{userName} покинул чат";
                    Console.WriteLine(message);
                    await _server.BroadcastMessageAsync(message, Id);
                    break;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            _server.RemoveConnection(Id);
        }
    }
    
    protected internal void Close()
    {
        Writer.Close();
        Reader.Close();
        _client.Close();
    }
}