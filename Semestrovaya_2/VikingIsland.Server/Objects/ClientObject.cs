using System.Net.Sockets;

namespace VikingIsland.Server.Objects;

internal class ClientObject
{
    public string Id { get;} = Guid
        .NewGuid()
        .ToString();

    public string? PlayerName;

    public StreamWriter Writer { get;}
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
            while (true)
            {
                var message = await Reader.ReadLineAsync();

                if (message is null)
                    break;
                
                await _server.HandleMessageAsync(this, message);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            _server.RemoveConnection(Id);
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